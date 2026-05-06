using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GDCHWP8
{
    public class Feed
    {
        [JsonProperty("feed_title")]
        public string FeedTitle { get; set; }

        [JsonProperty("items")]
        public List<Highlight> Items { get; set; }
    }
}
