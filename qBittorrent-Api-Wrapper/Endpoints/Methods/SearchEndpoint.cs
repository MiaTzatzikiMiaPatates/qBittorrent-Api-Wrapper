using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Endpoints.Methods
{
    internal class SearchEndpoint : EndpointBase
    {
        public SearchEndpoint(string host) : base(host) { }

        public string StartSearch() => Format(ApiNames.search, "start");
        public string StopSearch() => Format(ApiNames.search, "stop");
        public string GetSearchStatus() => Format(ApiNames.search, "status");
        public string GetSearchResults() => Format(ApiNames.search, "results");
        public string DeleteSearch() => Format(ApiNames.search, "delete");
        public string GetSearchPlugins() => Format(ApiNames.search, "plugins");
        public string InstallSearchPlugin() => Format(ApiNames.search, "installPlugin");
        public string UninstallSearchPlugin() => Format(ApiNames.search, "uninstallPlugin");
        public string EnableSearchPlugin() => Format(ApiNames.search, "enablePlugin");
        public string UpdateSearchPlugin() => Format(ApiNames.search, "updatePlugins");
    }
}
