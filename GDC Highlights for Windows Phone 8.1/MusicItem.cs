using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDC_Highlights_for_Windows_Phone_8._1
{
    public class MusicItem
    {
        public string Title { get; set; }
        public string Content { get; set; }
    }

    public class MusicRoot
    {
        public string feed_title { get; set; }
        public List<MusicItem> items { get; set; }
    }
}
