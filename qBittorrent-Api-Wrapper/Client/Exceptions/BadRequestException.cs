using System.Net;

namespace qBittorrent_Api_Wrapper.Client.Exceptions
{
    [Serializable]
    public class BadRequestException : Exception
    {
        public HttpStatusCode statusCode { get; }

        public BadRequestException(string message, HttpStatusCode code) : base(message)
        {
            statusCode = code;
        }
    }
}
