using PluginApi.Descriptors;

namespace PluginApi.Rest
{
    /// <summary>
    /// REST endpoint handler
    /// </summary>
    public interface IRestHandler
    {
        /// <summary>
        /// REST endpoint handler method
        /// </summary>
        /// <param name="request">Request</param>
        /// <returns>Response</returns>
        HttpResponse Handler(HttpRequest request);
    }
}
