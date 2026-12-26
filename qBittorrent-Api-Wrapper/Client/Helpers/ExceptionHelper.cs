using qBittorrent_Api_Wrapper.Client.Exceptions;
using System.Net;

namespace qBittorrent_Api_Wrapper.Client.Helpers
{
    public class ExceptionHelper
    {
        public static async Task HandleException(HttpResponseMessage response)
        {
            string content = await response.Content.ReadAsStringAsync();

            throw response.StatusCode switch
            {
                HttpStatusCode.Conflict => new ConflictException(content, HttpStatusCode.Conflict),
                HttpStatusCode.NotFound => new NotFoundException(content, HttpStatusCode.NotFound),
                HttpStatusCode.UnsupportedMediaType => new UnsupportedMediaTypeException(content, HttpStatusCode.UnsupportedMediaType),
                HttpStatusCode.BadRequest => new BadRequestException(content, HttpStatusCode.BadRequest),
                HttpStatusCode.Forbidden => new ForbiddenException(content, HttpStatusCode.Forbidden),
                _ => new HttpRequestException(content)
            };
        }
    }
}
