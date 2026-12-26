using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.ClientRequests.Methods
{
    internal class AuthenticateClient
    {
        private ClientBase _client;

        public AuthenticateClient(ClientBase client)
        {
            _client = client;
        }

        public async void Logout(string endpoint)
        {
            await _client.Get(endpoint);
        }
    }
}
