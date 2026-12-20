using Service.HttpServer;
using Service.RestEndPoint;

namespace Service.Http
{
    /// <summary>
    /// Provides a singleton factory for creating IHttpServer instances bound to a specified port.
    /// </summary>
    /// <remarks>Uses Lazy<HttpServerFactory> for lazy, thread-safe singleton initialization. Use
    /// HttpServerFactory.Instance.GetServer(port) to obtain an IHttpServer; callers are responsible for managing the
    /// returned server's lifecycle (starting and disposing as appropriate).</remarks>
    public class HttpServerFactory
    {
        #region Singleton

        private static readonly Lazy<HttpServerFactory> lazy = new Lazy<HttpServerFactory>(() => new HttpServerFactory());

        public static HttpServerFactory Instance { get { return lazy.Value; } }

        private HttpServerFactory()
        {
        }

        #endregion

        /// <summary>
        /// Creates an HTTP Server on the given port.
        /// </summary>
        /// <param name="ip">IP address</param>
        /// <param name="port">Port</param>
        /// <returns>The HTTP Server</returns>
        public IHttpServer CreateHttpServer(string ip, int port)
        {
            var router = new RequestRouter();
            return new HttpServer(ip, port, router);
        }
    }
}
