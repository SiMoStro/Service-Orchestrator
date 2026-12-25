using PluginApi.Rest;
using PluginApi.Descriptors;

namespace Service.RestEndPoint
{
    internal class RoughByeHandler : IRestHandler
    {
        public RoughByeHandler()
        {
        }

        public HttpResponse Handler(HttpRequest request)
        {
            HttpResponse reply = new HttpResponse();
            reply.SetBadRequest();
            reply.Message = $"Hey {request.EndPoint}... why don't you go and fuck yourself?";
            return reply;
        }
    }
}
