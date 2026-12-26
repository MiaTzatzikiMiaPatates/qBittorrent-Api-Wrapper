using qBittorrent_Api_Wrapper.Models.Application;
using System.Net;
using System.Text.Json;

namespace qBittorrent_Api_Wrapper.ClientRequests.Methods
{
    internal class ApplicationClient
    {
        private ClientBase _client;

        public ApplicationClient(ClientBase client)
        {
            _client = client;
        }

        public async Task<string?> GetApplicationVersion(string url)
        {
            var response = await _client.Get(url);

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string?> GetApiVersion(string url)
        {
            var response = await _client.Get(url);

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<BuildInfo?> GetBuildInfo(string url)
        {
            var response = await _client.Get(url);
            BuildInfo? content = JsonSerializer.Deserialize<BuildInfo?>(await response.Content.ReadAsStringAsync());

            return content;
        }

        public async Task ShutDown(string url)
        {
            await _client.Post(url);
        }

        public async Task<ApplicationPreferences?> GetApplicationPreferences(string url)
        {
            var response = await _client.Get(url);
            var content = JsonSerializer.Deserialize<ApplicationPreferences?>(await response.Content.ReadAsStringAsync());

            return content;
        }


        // Preferences to modify can be found from GetApplicationPreferences
        public async Task<(HttpStatusCode, IReadOnlyDictionary<string, object>)> SetApplicationPreferences(string url, Dictionary<string, object> data)
        {
            string jsonData = JsonSerializer.Serialize(data);
            StringContent content = new StringContent($"json={Uri.EscapeDataString(jsonData)}", _client.encoding, _client.contentType);

            var response = await _client.Post(url, content);

            return (response.StatusCode, data);
        }

        public async Task<string?> GetDefaultSavePath(string url)
        {
            var response = await _client.Get(url);

            return await response.Content.ReadAsStringAsync();
        }
    }
}
