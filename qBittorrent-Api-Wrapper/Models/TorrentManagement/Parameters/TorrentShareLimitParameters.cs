using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Models.TorrentManagement.Parameters
{
    public class TorrentShareLimitParameters
    {
        public float ratioLimit { get; set; }
        public int seedingTimeLimit { get; set; }
        public int inactiveSeedingTimeLimit { get; set; }
    }
}
