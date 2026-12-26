namespace qBittorrent_Api_Wrapper
{
    internal class EndpointBase
    {
        private readonly string baseRoute = "{0}/api/v2/{1}/{2}";
        private string _host;

        public EndpointBase(string host)
        {
            _host = host;
        }

        protected string Format(string apiName, string methodName)
        {
            return string.Format(baseRoute, _host, apiName, methodName);
        }
    }
}
