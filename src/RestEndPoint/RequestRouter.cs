using Service;
using Service.Logger;
using PluginApi.Rest;
using PluginApi.Logging;
using PluginApi.Descriptors;

namespace Service.RestEndPoint
{
    /// <summary>
    /// Routes HTTP requests to registered REST handlers.
    /// </summary>
    /// <remarks>Rejects requests that do not contain the required magic word and returns an error response
    /// when no matching route is registered.</remarks>
    internal sealed class RequestRouter : IRestApi
    {
        private object _lock = new object();

        private ILogger _logger;

        private RoughByeHandler _roughBye = new RoughByeHandler();

        private readonly Dictionary<(string, string), IRestHandler> _routes = new Dictionary<(string, string), IRestHandler>();
        
        public string? MagicHeader { get; set; }

        internal RequestRouter()
        {
            _logger = LoggerFactory.Instance.CreateLogger("RequestRouter");
            Register("POST", "/api/ping", new PingHandler());
        }

        /// <summary>
        /// Registers a handler for a specific HTTP method and path.<br />
        /// For example, you can register a handler for "GET /users" or "POST /orders".<br />
        /// When a request comes in, the router will look up the appropriate handler based on the method and path, and invoke it to generate a response.
        /// </summary>
        /// <param name="method">The method name (e.g.: "GET", "POST")</param>
        /// <param name="path">The path (e.g.: "/users", "/orders")</param>
        /// <param name="handler">The handler function (receives an HttpRequest and returns an HttpResponse)</param>
        public void Register(string method, string path, IRestHandler handler)
        {
            _logger.Key("Register").T("Method", method).T("Path", path).T("Handler", handler.GetType().Name).Flush();
            _routes[(method, path)] = handler;
        }

        /// <summary>
        /// Dispatches an HTTP request to the matching route or returns an appropriate error response.
        /// </summary>
        /// <remarks>Requests missing the required magic word are handled by the configured rejection
        /// handler.</remarks>
        /// <param name="request">The HTTP request to dispatch</param>
        /// <returns>The HTTP response produced by the route handler or an error response.</returns>
        public HttpResponse Dispatch(HttpRequest request)
        {
            lock(_lock)
            {
                if (string.IsNullOrEmpty(MagicHeader) || !request.Headers.ContainsKey(MagicHeader))
                {
                    _logger.Key("The request misses the magic word!").T("ID", request.ClientId ?? "").Flush();
                    return _roughBye.Handler(request);
                }

                _routes.TryGetValue((request.Method, request.Path), out var handler);

                if (handler != null)
                {
                    return handler.Handler(request);
                }

                return new HttpResponse { StatusCode = 404, Body = $"Cannot handle {request.Path}" };
            }
        }
    }
}
