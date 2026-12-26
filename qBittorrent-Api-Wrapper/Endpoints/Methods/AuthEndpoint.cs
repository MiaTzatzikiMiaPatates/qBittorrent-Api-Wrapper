namespace qBittorrent_Api_Wrapper.Endpoints.Methods
{
    internal class AuthEndpoint : EndpointBase
    {
        public AuthEndpoint(string host) : base(host) { }

        public string Login() => Format(ApiNames.authentication, "login");
        public string Logout() => Format(ApiNames.authentication, "logout");
    }
}
