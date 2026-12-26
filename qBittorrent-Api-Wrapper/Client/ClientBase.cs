using qBittorrent_Api_Wrapper.Client.Helpers;
using qBittorrent_Api_Wrapper.ClientRequests;
using System.Text;

namespace qBittorrent_Api_Wrapper
{
    internal class ClientBase
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private readonly Authenticator _authenticator;
        public Encoding encoding { get; } = Encoding.UTF8;
        public string contentType { get; } = "application/x-www-form-urlencoded";

        public ClientBase(string username, string password, string authEndpoint)
        {
            _authenticator = new Authenticator(username, password, authEndpoint);
        }

        private async Task<HttpResponseMessage> SendRequest(string url, HttpMethod httpMethod, HttpContent? httpContent = null)
        {
            await _authenticator.EnsureAuthentication();

            Uri uriString = new Uri(url);
            _httpClient.DefaultRequestHeaders.Add("Cookie", _authenticator.authToken);

            var response = httpMethod.Method switch
            {
                "GET" => await _httpClient.GetAsync(uriString),
                "POST" => await _httpClient.PostAsync(uriString, httpContent),
                _ => throw new Exception("Unsupported HTTP method")
            };

            if (!response.IsSuccessStatusCode)
            {
                await ExceptionHelper.HandleException(response);
            }

            return response;
        }

        public async Task<HttpResponseMessage> Get(string url)
        {
            return await SendRequest(url, HttpMethod.Get);
        }

        public async Task<HttpResponseMessage> Post(string url, StringContent content)
        {
            return await SendRequest(url, HttpMethod.Post, content);
        }

        public async Task<HttpResponseMessage> Post(string url, Dictionary<string, string> data)
        {
            return await SendRequest(url, HttpMethod.Post, new FormUrlEncodedContent(data));
        }

        public async Task<HttpResponseMessage> Post(string url)
        {
            return await SendRequest(url, HttpMethod.Post);
        }

        public async Task<HttpResponseMessage> Post(string url, MultipartFormDataContent content)
        {
            return await SendRequest(url, HttpMethod.Post, content);
        }
    }
}
