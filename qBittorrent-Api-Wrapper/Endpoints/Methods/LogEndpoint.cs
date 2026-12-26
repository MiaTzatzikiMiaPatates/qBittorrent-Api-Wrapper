using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Endpoints.Methods
{
    internal class LogEndpoint : EndpointBase
    {
        public LogEndpoint(string host) : base(host) { }

        public string GetLog() => Format(ApiNames.log, "main");
        public string GetPeerLog() => Format(ApiNames.log, "peers");
    }
}
