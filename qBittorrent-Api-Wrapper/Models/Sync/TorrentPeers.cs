using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Models.Sync
{
    public class TorrentPeers
    {
        public bool full_update { get; set; }
        public Dictionary<string,PeersInfo> peers { get; set; }
        public int rid { get; set; }
        public bool show_flags { get; set; }
    }

    public class PeersInfo
    {

    }

}


