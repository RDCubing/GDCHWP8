using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GDC_Highlights_for_Windows_Phone_8._1
{
    public class HighlightsRoot
    {
        [JsonProperty("feed_title")]
        public string FeedTitle { get; set; }

        [JsonProperty("items")]
        public List<HighlightItem> Items { get; set; }
    }

    public class HighlightItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("author")]
        public string Author { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("date_added")]
        public string DateAdded { get; set; }

        [JsonProperty("date_modified")]
        public string DateModified { get; set; }
    }
}
