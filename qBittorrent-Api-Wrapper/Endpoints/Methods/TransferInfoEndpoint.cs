using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Endpoints.Methods
{
    internal class TransferInfoEndpoint : EndpointBase
    {
        public TransferInfoEndpoint(string host) : base(host) { }

        public string GlobalTransferInfo() => Format(ApiNames.transferInfo, "info");
        public string AlternativeSpeedLimitsState() => Format(ApiNames.transferInfo, "speedLimitsMode");
        public string ToggleAlternativeSpeedLimits() => Format(ApiNames.transferInfo, "toggleSpeedLimitsMode");
        public string GetGlobalDownloadLimit() => Format(ApiNames.transferInfo, "downloadLimit");
        public string SetGlobalDownloadLimit() => Format(ApiNames.transferInfo, "setDownloadLimit");
        public string GetGlobalUploadLimit() => Format(ApiNames.transferInfo, "uploadLimit");
        public string SetGlobalUpdateLimit() => Format(ApiNames.transferInfo, "setUploadLimit");
        public string BanPeer() => Format(ApiNames.transferInfo, "banPeers");
    }
}
