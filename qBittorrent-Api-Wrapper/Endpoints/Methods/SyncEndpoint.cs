using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Endpoints.Methods
{
    internal class SyncEndpoint : EndpointBase
    {
        public SyncEndpoint(string host) : base(host) { }

        public string MainData() => Format(ApiNames.sync, "maindata");
        public string TorrentPeersData() => Format(ApiNames.sync, "torrentPeers");
    }
}
