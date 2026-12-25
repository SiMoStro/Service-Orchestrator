using PluginApi.Rest;
using PluginApi.Descriptors;

namespace Service.RestEndPoint
{
    public sealed class PingHandler : IRestHandler
    {
        public PingHandler()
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
