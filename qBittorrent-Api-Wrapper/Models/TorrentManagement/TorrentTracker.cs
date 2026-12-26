using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Models.TorrentManagement
{
    public class TorrentTrackers
    {
        public string url { get; set; }
        public int status { get; set; }
        public int tier { get; set; }
        public int num_peers { get; set; }
        public int num_seeds { get; set; }
        public int num_leeches { get; set; }
        public int num_downloaded { get; set; }
        public string msg { get; set; }
    }
}
