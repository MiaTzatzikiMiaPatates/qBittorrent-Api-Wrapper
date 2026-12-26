using System.Net;

namespace qBittorrent_Api_Wrapper.Client.Exceptions
{
    [Serializable]
    public class ConflictException : Exception
    {
        public HttpStatusCode statusCode { get; }

        public ConflictException(string message, HttpStatusCode code) : base(message)
        {
            statusCode = code;
        }

    }
}
