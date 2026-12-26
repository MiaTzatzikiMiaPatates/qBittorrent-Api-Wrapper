using System.Timers;

namespace qBittorrent_Api_Wrapper.ClientRequests
{
    internal class Authenticator
    {
        private static HttpClient? _httpClient = new HttpClient();
        private string _username;
        private string _password;
        private string _authEndpoint;
        public string? authToken;

        public Authenticator(string username, string password, string authEndpoint)
        {
            _username = username;
            _password = password;
            _authEndpoint = authEndpoint;
        }

        public async void Authenticate()
        {
            var data = new Dictionary<string, string>
            {
                { "username", _username },
                { "password", _password }
            };

            var content = new FormUrlEncodedContent(data);
            var response = await _httpClient.PostAsync(_authEndpoint, content);
            //var response = await Post(_authEndpoint, data);
            authToken = ParseAuthenticationToken(response);
        }

        private string ParseAuthenticationToken(HttpResponseMessage response)
        {
            return response.Headers.GetValues("set-cookie").First().Split(";")[0];
        }

        public async Task EnsureAuthentication()
        {
            if (authToken == null) Authenticate();

            while (string.IsNullOrEmpty(authToken))
            {
                await Task.Delay(100);
            }
        }
    }
}
