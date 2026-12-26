using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Models.Log
{
    public class PeerLog
    {
        public int id { get; set; }
        public string ip { get; set; }
        public int timestamp { get; set; }
        public bool blocked { get; set; }
        public string reason { get; set; }
    }
}
