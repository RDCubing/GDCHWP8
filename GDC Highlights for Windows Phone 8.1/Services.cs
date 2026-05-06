using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Windows.Web.Http;
using Newtonsoft.Json;

namespace GDC_Highlights_for_Windows_Phone_8._1
{
    public class DataService
    {
        private const string BASE_URL = "https://gist.githubusercontent.com/RDCubing/44671b4e680aba470e4b96cff5eb5840/raw/highlights.json";
        private const string MUSIC_BASE_URL = "https://gist.githubusercontent.com/RDCubing/6da60e67b12cfaded23f3f4392f4fb37/raw/chrismusic.json";

        public async Task<List<HighlightItem>> GetHighlightsAsync()
        {
            try
            {
                var client = new HttpClient();

                // ⚡ cache buster using timestamp
                var url = $"{BASE_URL}?t={DateTime.UtcNow.Ticks}";

                var json = await client.GetStringAsync(new Uri(url));

                var root = JsonConvert.DeserializeObject<HighlightsRoot>(json);

                return root?.Items ?? new List<HighlightItem>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("ERROR: " + ex.Message);
                return new List<HighlightItem>();
            }
        }

        public async Task<List<MusicItem>> GetMusicAsync()
        {
            try
            {
                var client = new HttpClient();

                // ⚡ cache buster (same style as Highlights)
                var url = $"{MUSIC_BASE_URL}?t={DateTime.UtcNow.Ticks}";

                var json = await client.GetStringAsync(new Uri(url));

                var root = JsonConvert.DeserializeObject<MusicRoot>(json);

                return root?.items ?? new List<MusicItem>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("MUSIC ERROR: " + ex.Message);
                return new List<MusicItem>();
            }
        }
    }
}
