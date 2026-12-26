using System.Net;

namespace qBittorrent_Api_Wrapper.Client.Exceptions
{
    [Serializable]
    public class NotFoundException : Exception
    {
        public HttpStatusCode statusCode { get; }

        public NotFoundException(string message, HttpStatusCode code) : base(message)
        {
            statusCode = code;
        }
    }
}
