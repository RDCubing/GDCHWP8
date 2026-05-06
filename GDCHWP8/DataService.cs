using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Windows.Web.Http;
using Windows.Web.Syndication;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using System.Net;
using Windows.Storage;
using System.Diagnostics;

namespace GDCHWP8
{
    public static class DataService
    {
        private static string baseUrl =
            "https://gist.githubusercontent.com/RDCubing/44671b4e680aba470e4b96cff5eb5840/raw/highlights.json";

        public static async Task<Feed> GetFeed()
        {
            Debug.WriteLine("📡 GetFeed() called with default URL");
            return await GetFeed(baseUrl);
        }

        public static async Task<Feed> GetFeed(string url)
        {
            Debug.WriteLine("🌐 GetFeed(string) called");
            Debug.WriteLine("🔗 URL: " + url);

            try
            {
                var client = new HttpClient();

                Debug.WriteLine("⬇️ Downloading feed...");

                var response = await client.GetStringAsync(new Uri(url));

                Debug.WriteLine("✅ Download complete");
                Debug.WriteLine("📄 Raw length: " + response.Length);

                response = response.TrimStart();

                if (response.StartsWith("{"))
                {
                    Debug.WriteLine("📦 JSON detected");
                    var json = JsonConvert.DeserializeObject<Feed>(response);
                    Debug.WriteLine("✅ JSON parsed successfully");
                    return json;
                }

                if (response.StartsWith("<"))
                {
                    Debug.WriteLine("📡 RSS detected");
                    return await ParseRss(url);
                }

                Debug.WriteLine("❌ Unsupported format");
                throw new Exception("Unsupported feed format");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("🔥 GetFeed ERROR: " + ex.Message);
                throw;
            }
        }

        private static async Task<string> DownloadImageToLocalAsync(string imageUrl)
        {
            Debug.WriteLine("🖼 DownloadImageToLocalAsync called");
            Debug.WriteLine("🔗 Image URL: " + imageUrl);

            try
            {
                if (string.IsNullOrWhiteSpace(imageUrl))
                {
                    Debug.WriteLine("⚠️ Empty image URL");
                    return null;
                }

                var folder = await ApplicationData.Current.LocalFolder
                    .CreateFolderAsync("rss_images", CreationCollisionOption.OpenIfExists);

                Debug.WriteLine("📁 Image folder ready");

                var fileName = Guid.NewGuid().ToString() + ".jpg";
                var file = await folder.CreateFileAsync(fileName, CreationCollisionOption.ReplaceExisting);

                Debug.WriteLine("💾 Saving image as: " + fileName);

                var client = new HttpClient();
                var buffer = await client.GetBufferAsync(new Uri(imageUrl));

                Debug.WriteLine("⬇️ Image downloaded (" + buffer.Length + " bytes)");

                await FileIO.WriteBufferAsync(file, buffer);

                var localPath = "ms-appdata:///local/rss_images/" + fileName;

                Debug.WriteLine("✅ Image saved locally: " + localPath);

                return localPath;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("🔥 Image download failed: " + ex.Message);
                return null;
            }
        }

        private static string ExtractImage(SyndicationItem item)
        {
            Debug.WriteLine("🔍 ExtractImage called (ENHANCED)");

            try
            {
                // 1. Check Enclosures (VERY IMPORTANT)
                foreach (var link in item.Links)
                {
                    if (link.Relationship != null &&
                        link.Relationship.ToLower() == "enclosure" &&
                        link.Uri != null)
                    {
                        Debug.WriteLine("🖼 Found enclosure image");
                        return link.Uri.ToString();
                    }
                }

                // 2. Check Media Content (some feeds use this)
                foreach (var link in item.Links)
                {
                    if (link.MediaType != null &&
                        link.MediaType.StartsWith("image"))
                    {
                        Debug.WriteLine("🖼 Found media:image");
                        return link.Uri.ToString();
                    }
                }

                // 3. Try to extract <img> from HTML content
                string html =
                    item.Summary?.Text ??
                    item.Content?.Text ??
                    "";

                var match = Regex.Match(html,
                    "<img[^>]+src=[\"'](?<url>[^\"']+)[\"']",
                    RegexOptions.IgnoreCase);

                if (match.Success)
                {
                    Debug.WriteLine("🖼 Found image in HTML content");
                    return match.Groups["url"].Value;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("⚠️ ExtractImage error: " + ex.Message);
            }

            Debug.WriteLine("❌ No image found anywhere");
            return null;
        }

        private static async Task<Feed> ParseRss(string url)
        {
            Debug.WriteLine("📡 ParseRss started");

            try
            {
                var client = new SyndicationClient();
                var feedResult = await client.RetrieveFeedAsync(new Uri(url));

                Debug.WriteLine("📦 RSS loaded");
                Debug.WriteLine("📰 Feed title: " + feedResult.Title?.Text);
                Debug.WriteLine("📊 Items count: " + feedResult.Items.Count);

                var feed = new Feed
                {
                    FeedTitle = feedResult.Title?.Text ?? "RSS Feed",
                    Items = new List<Highlight>()
                };

                foreach (var item in feedResult.Items)
                {
                    Debug.WriteLine("---- ITEM START ----");

                    string rawContent =
                        item.Summary?.Text ??
                        item.Content?.Text ??
                        "";

                    Debug.WriteLine("📝 Title: " + item.Title?.Text);

                    string imageUrl = ExtractImage(item);
                    Debug.WriteLine("🖼 Extracted image: " + imageUrl);

                    string localImage = await DownloadImageToLocalAsync(imageUrl);

                    if (string.IsNullOrWhiteSpace(localImage))
                    {
                        Debug.WriteLine("⚠️ Using fallback image");
                        localImage = "ms-appx:///Assets/placeholder.png";
                    }

                    feed.Items.Add(new Highlight
                    {
                        Title = StripHtml(item.Title?.Text),
                        Author = item.Authors.Count > 0 ? item.Authors[0].Name : "Unknown",
                        Content = StripHtml(rawContent),
                        DateAdded = item.PublishedDate.DateTime.ToString(),
                        Image = localImage
                    });

                    Debug.WriteLine("✅ ITEM ADDED");
                }

                Debug.WriteLine("📦 RSS parsing complete");
                return feed;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("🔥 ParseRss ERROR: " + ex.Message);
                throw;
            }
        }

        public static async Task ClearRssImageCacheAsync()
        {
            try
            {
                var local = ApplicationData.Current.LocalFolder;

                Debug.WriteLine("🧹 CACHE CLEANUP START");

                var folder = await local.CreateFolderAsync(
                    "rss_images",
                    CreationCollisionOption.OpenIfExists);

                var filesBefore = await folder.GetFilesAsync();
                long sizeBefore = await GetFolderSizeAsync(folder);

                Debug.WriteLine("📦 BEFORE COUNT: " + filesBefore.Count);
                Debug.WriteLine("📦 BEFORE SIZE: " + FormatBytes(sizeBefore));

                foreach (var file in filesBefore)
                {
                    Debug.WriteLine("🗑 Deleting: " + file.Name);
                    await file.DeleteAsync();
                }

                var filesAfter = await folder.GetFilesAsync();
                long sizeAfter = await GetFolderSizeAsync(folder);

                Debug.WriteLine("🧹 AFTER COUNT: " + filesAfter.Count);
                Debug.WriteLine("🧹 AFTER SIZE: " + FormatBytes(sizeAfter));

                Debug.WriteLine("✅ CACHE CLEANUP DONE");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("🔥 Cleanup error: " + ex.Message);
            }
        }

        private static async Task<long> GetFolderSizeAsync(StorageFolder folder)
        {
            long size = 0;

            var files = await folder.GetFilesAsync();

            foreach (var file in files)
            {
                var props = await file.GetBasicPropertiesAsync();
                size += (long)props.Size;
            }

            return size;
        }

        private static string FormatBytes(long bytes)
        {
            if (bytes < 1024)
                return bytes + " B";

            double kb = bytes / 1024.0;
            if (kb < 1024)
                return kb.ToString("F2") + " KB";

            double mb = kb / 1024.0;
            return mb.ToString("F2") + " MB";
        }

        private static string StripHtml(string input)
        {
            if (string.IsNullOrEmpty(input))
                return "";

            input = Regex.Replace(input, "<br ?/?>", "\n", RegexOptions.IgnoreCase);
            input = Regex.Replace(input, "</p>", "\n", RegexOptions.IgnoreCase);

            string text = Regex.Replace(input, "<.*?>", string.Empty);

            return WebUtility.HtmlDecode(text);
        }
    }
}