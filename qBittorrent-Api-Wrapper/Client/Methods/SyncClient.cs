using qBittorrent_Api_Wrapper.Models.Sync;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.ClientRequests.Methods
{
    internal class SyncClient
    {
        private ClientBase httpClient;

        public SyncClient(ClientBase httpClient)
        {

            this.httpClient = httpClient;
        }

        public async Task<MainData?> GetMainData(string url)
        {
            var response = await httpClient.Post(url);
            var content = JsonSerializer.Deserialize<MainData>(await response.Content.ReadAsStringAsync());

            return content;
        }

        public async Task<TorrentPeers?> GetTorrentPeersData(string url, string hash)
        {
            string param = !string.IsNullOrEmpty(hash) ? "?hash=" + hash : throw new Exception("Hash is needed");

            var response = await httpClient.Get(url + param);
            var content = JsonSerializer.Deserialize<TorrentPeers>(await response.Content.ReadAsStringAsync());

            return content;
        }
    }
}
