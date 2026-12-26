using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Models.Application
{
    public class BuildInfo
    {
        public string? qt { get; set; }
        public string? libtorrent { get; set; }
        public string? boost { get; set; }
        public string? openssl { get; set; }
        public int bitness { get; set; }
        public int statusCode { get; set; }
    }
}
