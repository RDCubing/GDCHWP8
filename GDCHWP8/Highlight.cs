using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Windows.UI.Xaml.Media.Imaging;

namespace GDCHWP8
{
    public class Highlight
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

        public string Image { get; set; }

        public BitmapImage ImageSource
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Image))
                    return new BitmapImage(new Uri("ms-appx:///Assets/placeholder.png"));

                return new BitmapImage(new Uri(Image));
            }
        }
    }
}
