using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Models.Log
{
    public class Log
    {
        public int id { get; set; }
        public string message { get; set; }
        public int timestamp { get; set; }
        public int type { get; set; }
    }
}
