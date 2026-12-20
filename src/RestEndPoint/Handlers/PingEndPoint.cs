using Service.Rest;
using Service.Descriptors;

namespace Service.RestEndPoint
{
    public sealed class PingEndPoint : IRestHandler
    {
        public PingEndPoint()
        {

        }

        public HttpResponse Handler(HttpRequest request)
        {
            HttpResponse reply = new();
            reply.SetOk();
            reply.Message = $"Pong @{DateTime.Now:HH:mm:ss}";
            return reply;
        }
    }
}
