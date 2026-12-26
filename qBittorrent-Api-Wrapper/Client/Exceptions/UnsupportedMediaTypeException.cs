using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Client.Exceptions
{
    [Serializable]
    public class UnsupportedMediaTypeException : Exception
    {
        public HttpStatusCode statusCode { get; }
        public UnsupportedMediaTypeException(string message, HttpStatusCode code) : base(message) 
        {
            statusCode = code;
        }
    }
}
