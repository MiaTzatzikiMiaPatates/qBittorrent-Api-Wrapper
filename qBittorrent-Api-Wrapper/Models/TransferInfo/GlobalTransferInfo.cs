using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Models.TransferInfo
{
    public class GlobalTransferInfo
    {
        public int dl_info_speed { get; set; }
        public int dl_info_data { get; set; }
        public int up_info_speed { get; set; }
        public int up_info_data { get; set; }
        public int dl_rate_limit { get; set; }
        public int up_rate_limit { get; set; }
        public int dht_nodes { get; set; }
        public string connection_status { get; set; }
    }
}
