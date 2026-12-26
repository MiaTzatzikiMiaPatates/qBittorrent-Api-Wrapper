using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Models.Sync
{
    public class MainData
    {
        public int rid { get; set; }
        public bool full_update { get; set; }
        public object torrents { get; set; }
        public string[] torrents_removed { get; set; }
        public object categories { get; set; }
        public string[] categories_removed { get; set; }
        public string[] tags { get; set; }
        public string[] tags_removed { get; set; }
        public object server_state { get; set; }
    }
}
