using qBittorrent_Api_Wrapper.Client.Helpers;
using qBittorrent_Api_Wrapper.Models.Rss;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace qBittorrent_Api_Wrapper.Client.Methods
{
    internal class RssClient
    {
        private readonly ClientBase _client;

        public RssClient(ClientBase client)
        {
            _client = client;
        }

        public async Task<HttpResponseMessage> AddFolder(string url, string path)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(path, nameof(path)));
        }

        public async Task<HttpResponseMessage> AddFeed(string url, string urlRssFeed, string? path)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(urlRssFeed, "url", path, nameof(path)));
        }

        public async Task<HttpResponseMessage> RemoveFeed(string url, string path)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(path, nameof(path)));
        }

        public async Task<HttpResponseMessage> MoveFeed(string url, string itemPath, string destPath)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(itemPath, nameof(itemPath), destPath, nameof(destPath)));
        }

        public async Task<Dictionary<string, Dictionary<string, string>>?> GetAllItems(string url)
        {
            var response = await _client.Get(url);

            JsonSerializerOptions options = new()
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            var content = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(await response.Content.ReadAsStringAsync(), options);

            return content;
        }

        public async Task<Dictionary<string, RssFeed>?> GetAllItems(string url, bool withData)
        {
            var response = await _client.Get(url + ClientHelper.CreateUrlParameters(nameof(withData), withData.ToString()));

            JsonSerializerOptions options = new()
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            var content = JsonSerializer.Deserialize<Dictionary<string, RssFeed>>(await response.Content.ReadAsStringAsync(), options);

            return content;
        }


        // NEED REFACTORING 
        public async Task<HttpResponseMessage> MarkAsRead(string url, string itemPath, string? articleId)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"itemPath={itemPath}");

            if (articleId != null) sb.Append($"&articleId={articleId}");

            StringContent content = new StringContent(sb.ToString(), _client.encoding, _client.contentType);

            return await _client.Post(url, content);
        }

        public async Task<HttpResponseMessage> RefreshItem(string url, string itemPath)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(itemPath, nameof(itemPath)));
        }

        public async Task<HttpResponseMessage> SetAutoDownloadingRule(string url, string ruleName, RssRulesDefinition ruleDef)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(ruleName, nameof(ruleName), ruleDef, nameof(ruleDef)));
        }

        public async Task<HttpResponseMessage> RenameAutoDownloadingRule(string url, string ruleName, string newRuleName)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(ruleName, nameof(ruleName), newRuleName, nameof(newRuleName)));
        }

        public async Task<HttpResponseMessage> RemoveAutoDownloadingRule(string url, string ruleName)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(ruleName, nameof(ruleName)));
        }

        public async Task<Dictionary<string, RssRulesDefinition>?> GetAllAutoDownloadingRules(string url)
        {
            var response = await _client.Get(url);
            var content = JsonSerializer.Deserialize<Dictionary<string, RssRulesDefinition>>(await response.Content.ReadAsStringAsync());

            return content;
        }

        public async Task<IEnumerable<KeyValuePair<string, IEnumerable<string>>>> GetArticlesByRule(string url, string ruleName)
        {
            //StringContent content = new StringContent($"ruleName={ruleName}", _client.encoding, _client.contentType);
            StringContent content = ClientHelper.CreateStringContent(ruleName, nameof(ruleName));
            var response = await _client.Post(url, content);
            var json = JsonSerializer.Deserialize<IEnumerable<KeyValuePair<string, IEnumerable<string>>>>(await response.Content.ReadAsStringAsync());

            return json;
        }

    }
}
