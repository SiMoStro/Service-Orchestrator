using PluginApi.Descriptors;
using PluginApi.Network;
using PluginApi.Rest;

namespace Service.RestEndPoint
{
    internal class HttpStatsHandler : IRestHandler
    {
        IHttpServerStatistics _stats;

        public HttpStatsHandler(IHttpServerStatistics stats)
        {
            _stats = stats;
        }

        public HttpResponse Handler(HttpRequest request)
        {
            HttpResponse reply = new();
            reply.SetOk();
            if (_stats != null)
            {
                string msg = $"Pong @{DateTime.Now:HH:mm:ss}";
                msg += Environment.NewLine + _stats.SerializeToJson();
                reply.Message = msg;
            }
            else
            {
                reply.Message = $"Statistics not available.";
            }
            return reply;
        }
    }
}
