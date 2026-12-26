using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Models.TorrentManagement.Parameters
{
    internal class EditTrackers
    {
        public string hash { get; set; }
        public string origUrl { get; set; }
        public string newUrl { get; set; }
    }
}
