using qBittorrent_Api_Wrapper.Models.TransferInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.ClientRequests.Methods
{
    internal class TransferInfoClient
    {
        private ClientBase _client;

        public TransferInfoClient(ClientBase client)
        {
            _client = client;
        }

        public async Task<GlobalTransferInfo?> GetGlobalTransferInfo(string url)
        {
            var response = await _client.Post(url);

            var content = JsonSerializer.Deserialize<GlobalTransferInfo>(await response.Content.ReadAsStringAsync());

            return content;
        }

        public async Task<string> GetAlternativeSpeedLimitState(string url)
        {
            var response = await _client.Post(url);

            return await response.Content.ReadAsStringAsync();
        }

        public async Task ToggleAlternativeSpeedLimits(string url)
        {
            await _client.Post(url);
        }

        public async Task<string> GetGlobalDownloadLimit(string url)
        {
            var response = await _client.Post(url);

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<(HttpResponseMessage, IReadOnlyDictionary<string, string>)> SetGlobalDownloadLimit(string url, int download_limit)
        {
            Dictionary<string, string> data = new Dictionary<string, string>()
            {
                { "limit", download_limit.ToString() }
            };
            StringContent content = new StringContent($"limit={download_limit}", _client.encoding, _client.contentType);

            var result = await _client.Post(url, content);

            return (result, data);
        }

        public async Task<string> GetGlobalUploadLimit(string url)
        {
            var response = await _client.Post(url);

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<(HttpResponseMessage, IReadOnlyDictionary<string, string>)> SetGlobalUploadLimit(string url, int upload_limit)
        {
            Dictionary<string, string> data = new Dictionary<string, string>()
            {
                { "limit", upload_limit.ToString() }
            };

            var result = await _client.Post(url, data);

            return (result, data);
        }

        //User can give either a string or a list of strings containing IP:PORT
        public async Task BanPeers<T>(string url, T peers)
        {
            string stringPeers = "";

            if (peers is string)
            {
                stringPeers = peers.ToString();
            }
            else if (peers is List<string> peersList)
            {
                stringPeers = string.Join("|", peersList.Select(x => x));
            }

            Dictionary<string, string> data = new Dictionary<string, string>()
            {
                { "peers", stringPeers }
            };

            await _client.Post(url, data);
        }
    }
}
