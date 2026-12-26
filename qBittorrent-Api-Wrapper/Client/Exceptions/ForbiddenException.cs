using System.Net;

namespace qBittorrent_Api_Wrapper.Client.Exceptions
{
    [Serializable]
    public class ForbiddenException : Exception
    {
        public HttpStatusCode statusCode { get; }

        public ForbiddenException(string message, HttpStatusCode code) : base(message)
        {
            statusCode = code;
        }
    }
}
