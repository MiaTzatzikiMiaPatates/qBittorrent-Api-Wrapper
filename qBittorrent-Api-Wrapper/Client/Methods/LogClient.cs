using qBittorrent_Api_Wrapper.Models.Log;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.ClientRequests.Methods
{
    internal class LogClient
    {
        private ClientBase httpClient;

        public LogClient(ClientBase client)
        {
            httpClient = client;
        }
        public async Task<List<Log>?> GetLog(string url, Dictionary<string, object> data)
        {
            string param = data == null ? "" : "?" + string.Join("&", data.Select(x => x.Key + "=" + x.Value));

            var response = await httpClient.Get(url + param);
            var content = JsonSerializer.Deserialize<List<Log>?>(await response.Content.ReadAsStringAsync());

            return content;
        }

        public async Task<List<PeerLog>?> GetPeerLog(string url)
        {
            var response = await httpClient.Get(url);
            var content = JsonSerializer.Deserialize<List<PeerLog>>(await response.Content.ReadAsStringAsync());

            return content;
        }
    }
}
