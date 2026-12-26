using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Endpoints.Methods
{
    internal class RssEndpoint : EndpointBase
    {
        public RssEndpoint(string host) : base(host) { }

        public string AddFolder() => Format(ApiNames.rss, "addFolder");
        public string AddFeed() => Format(ApiNames.rss, "addFeed");
        public string RemoveItem() => Format(ApiNames.rss, "removeItem");
        public string MoveItem() => Format(ApiNames.rss, "moveItem");
        public string GetAllItems() => Format(ApiNames.rss, "items");
        public string MarkAsRead() => Format(ApiNames.rss, "markAsRead");
        public string RefreshItem() => Format(ApiNames.rss, "refreshItem");
        public string SetAutoDownloadingRule() => Format(ApiNames.rss, "setRule");
        public string RenameAutoDownloadingRule() => Format(ApiNames.rss, "renameRule");
        public string RemoveAutoDownloadingRule() => Format(ApiNames.rss, "removeRule");
        public string GetAllAutoDownloadingRules() => Format(ApiNames.rss, "rules");
        public string GetAllArticlesMatchingRule() => Format(ApiNames.rss, "matchingArticles");
    }
}
