using System;
using System.Collections.Generic;
using System.Linq;
using Windows.Storage;
using Newtonsoft.Json;

namespace GDCHWP8
{
    public static class FeedStore
    {
        private static ApplicationDataContainer local =
            ApplicationData.Current.LocalSettings;

        private const string KEY = "Feeds";

        public static List<string> GetFeeds()
        {
            try
            {
                if (!local.Values.ContainsKey(KEY))
                    return new List<string>();

                var raw = local.Values[KEY] as string;

                if (string.IsNullOrWhiteSpace(raw))
                    return new List<string>();

                var list = JsonConvert.DeserializeObject<List<string>>(raw);

                if (list == null)
                    return new List<string>();

                return list
                    .Select(x => x == null ? null : x.Trim())
                    .Where(x =>
                    {
                        Uri uri;
                        return !string.IsNullOrWhiteSpace(x) &&
                               x != "[]" &&
                               Uri.TryCreate(x, UriKind.Absolute, out uri);
                    })
                    .Distinct()
                    .ToList();
            }
            catch
            {
                return new List<string>();
            }
        }

        public static void SaveFeeds(List<string> feeds)
        {
            var clean = feeds
                .Select(x => x == null ? null : x.Trim())
                .Where(x =>
                {
                    Uri uri;
                    return !string.IsNullOrWhiteSpace(x) &&
                           x != "[]" &&
                           Uri.TryCreate(x, UriKind.Absolute, out uri);
                })
                .Distinct()
                .ToList();

            local.Values[KEY] = JsonConvert.SerializeObject(clean);
        }
    }
}