using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Models.TorrentManagement
{
    public class TorrentContents
    {
        public int index { get; set; }
        public string name { get; set; }
        public float size { get; set; }
        public float progress { get; set; }
        public int priority { get; set; }
        public bool is_seed { get; set; }
        public int[] piece_range { get; set; }
        public int availability { get; set; }
    }
}
