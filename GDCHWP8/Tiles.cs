using System;
using Windows.Data.Xml.Dom;
using Windows.UI.Notifications;

namespace GDCHWP8
{
    public static class TileService
    {
        public static void UpdateLiveTile(Feed feed)
        {
            try
            {
                if (feed?.Items == null || feed.Items.Count == 0)
                    return;

                var item = feed.Items[0];

                // Square tile (this is what people call "medium")
                var squareXml =
                    TileUpdateManager.GetTemplateContent(TileTemplateType.TileSquare150x150PeekImageAndText01);

                // Wide tile
                var wideXml =
                    TileUpdateManager.GetTemplateContent(TileTemplateType.TileWide310x150ImageAndText01);

                Apply(squareXml, item, includeImage: false);
                Apply(wideXml, item, includeImage: true);

                // IMPORTANT:
                // Combine both templates into ONE tile payload
                var visual = squareXml.GetElementsByTagName("visual")[0] as XmlElement;

                var importedWideBinding =
                    squareXml.ImportNode(
                        wideXml.GetElementsByTagName("binding")[0],
                        true);

                visual.AppendChild(importedWideBinding);

                var notification = new TileNotification(squareXml)
                {
                    ExpirationTime = DateTimeOffset.UtcNow.AddHours(4)
                };

                var updater = TileUpdateManager.CreateTileUpdaterForApplication();
                updater.EnableNotificationQueue(true);
                updater.Update(notification);

                System.Diagnostics.Debug.WriteLine("📌 Tile updated (square + wide combined)");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("❌ Tile update failed: " + ex.Message);
            }
        }

        private static void Apply(XmlDocument tileXml, Highlight item, bool includeImage)
        {
            var images = tileXml.GetElementsByTagName("image");
            var texts = tileXml.GetElementsByTagName("text");

            if (includeImage && images.Length > 0)
            {
                var img = (XmlElement)images[0];
                img.SetAttribute("src", item.Image);
                img.SetAttribute("alt", item.Title);
            }

            if (texts.Length > 0)
            {
                texts[0].InnerText = item.Title;
            }
        }
    }
}