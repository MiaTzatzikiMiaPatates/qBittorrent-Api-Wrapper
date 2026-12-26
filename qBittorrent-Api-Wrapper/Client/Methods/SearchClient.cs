using qBittorrent_Api_Wrapper.Client.Helpers;
using qBittorrent_Api_Wrapper.Models.Search;
using System.Text;
using System.Text.Json;

namespace qBittorrent_Api_Wrapper.Client.Methods
{
    internal class SearchClient
    {
        private readonly ClientBase _client;

        public SearchClient(ClientBase client)
        {
            _client = client;
        }

        public async Task<int> StartSearch<T>(string url, string pattern, T plugins, string category)
        {
            string? pluginsString = plugins switch
            {
                string p => plugins.ToString(),
                IEnumerable<string> pluginsEnumerable => string.Join("|", plugins),
                _ => throw new ArgumentException($"Unsupported type for {plugins}")
            };

            StringContent content = new StringContent($"pattern={pattern}&plugins={pluginsString}&category={category}", _client.encoding, _client.contentType);

            var response = await _client.Post(url, content);
            var startSearchContent = JsonSerializer.Deserialize<StartSearch>(await response.Content.ReadAsStringAsync());

            return startSearchContent.id;
        }

        public async Task<HttpResponseMessage> StopSearch(string url, int id)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(id, nameof(id)));
        }

        public async Task<IEnumerable<SearchStatus>?> GetSearchStatus(string url, int? id)
        {
            StringBuilder parameters = new StringBuilder();
            if (id != null) parameters.Append($"id={id}");

            StringContent content = new StringContent(parameters.ToString(), _client.encoding, _client.contentType);

            var response = await _client.Post(url, content);
            var searchStatusContent = JsonSerializer.Deserialize<IEnumerable<SearchStatus>>(await response.Content.ReadAsStringAsync());

            return searchStatusContent;
        }

        public async Task<SearchResult?> GetSearchResults(string url, int id, int? limit, int? offset)
        {
            StringBuilder parameters = new StringBuilder();
            parameters.Append($"id={id}");

            if (limit != null) parameters.Append($"&limit={limit}");
            if (offset != null) parameters.Append($"&offset={limit}");

            StringContent content = new StringContent(parameters.ToString(), _client.encoding, _client.contentType);


            for (int attempt = 0; attempt < 10; attempt++)
            {
                var response = await _client.Post(url, content);

                if (response.IsSuccessStatusCode)
                {
                    var searchResultContent = JsonSerializer.Deserialize<SearchResult>(await response.Content.ReadAsStringAsync());

                    if (searchResultContent != null)
                    {
                        if (searchResultContent.status.Equals("Running"))
                        {
                            await Task.Delay(2000);
                        }
                        else
                        {
                            return searchResultContent;
                        }
                    }
                }
            }

            return null;
        }

        public async Task<HttpResponseMessage> DeleteSearch(string url, int id)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(id, nameof(id)));
        }

        public async Task<IEnumerable<SearchPlugin>?> GetSearchPlugins(string url)
        {
            var response = _client.Get(url);
            var searchPluginContent = JsonSerializer.Deserialize<List<SearchPlugin>>(await response.Result.Content.ReadAsStringAsync());

            return searchPluginContent;
        }

        public async Task<HttpResponseMessage> InstallSearchPlugin<T>(string url, T sources)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(sources, nameof(sources)));
        }

        public async Task<HttpResponseMessage> UninstallSearchPlugin<T>(string url, T names)
        {

            StringContent content = ClientHelper.CreateStringContent(names, "names");

            return await _client.Post(url, content);
        }

        public async Task<HttpResponseMessage> EnableSearchPlugin<T>(string url, T names, bool enable)
        {
            StringContent content = ClientHelper.CreateStringContent(names, "names");

            return await _client.Post(url, content);
        }

        public async Task<HttpResponseMessage> UpdateSearchPlugins(string url)
        {
            return await _client.Post(url);
        }

    }
}
