using System.Net;
using System.Net.Sockets;
using PluginApi.Logging;
using PluginApi.Network;
using PluginApi.Rest;
using Service.Logger;
using Service.RestEndPoint;

namespace Service.Http
{
    internal sealed class HttpServer : IHttpServer
    {
        #region Private objects

        private readonly TcpListener? _listener;

        private readonly RequestRouter? _router;

        private readonly Thread? _mainLoop;

        private readonly int _port;

        private readonly ILogger _logger;

        #endregion

        /// <summary>
        /// HTTP server statistics, providing access to metrics such as the number of active connections and other relevant performance indicators.
        /// </summary>
        public HttpServerStatistics ServerStats { get; private set; }

        public IRestApi RestEndpoint => _router;

        /// <summary>
        /// Gets the HTTP server statistics.
        /// </summary>
        public IHttpServerStatistics Statistics => ServerStats;

        /// <summary>
        /// Initializes a new instance of the FbHttpServer class that listens for HTTP requests on the specified port
        /// and uses the provided router to handle incoming requests.
        /// </summary>
        /// <param name="port">The TCP port number on which the server will listen for incoming HTTP connections. Must be a valid port
        /// number between 0 and 65535.</param>
        /// <param name="router">The router instance responsible for dispatching HTTP requests to the appropriate handlers. Cannot be null.</param>
        public HttpServer(string ip, int port)
        {
            _logger = LoggerFactory.Instance.CreateLogger("httpsrv");
            _logger.Key("Constructor").T("IP", ip).T("Port", port).Flush();

            ServerStats = new HttpServerStatistics();

            try
            {
                IPAddress ipAddress = IPAddress.Parse(ip);
                _port = port;
                _listener = new TcpListener(ipAddress, port);
                _router = new RequestRouter();
                _mainLoop = new Thread(MainLoop) { IsBackground = true };
            }
            catch (Exception e)
            {
                _logger.Key("Constructor").T("Error", e.Message).Flush();
            }
        }

        /// <summary>
        /// Starts the main processing loop.
        /// </summary>
        /// <remarks>Call this method to begin the execution of the main loop. This method has no effect
        /// if the loop is already running.</remarks>
        public void Start()
        {
            if (_mainLoop == null || _mainLoop.IsAlive)
            {
                return;
            }

            _router?.Register("GET", "/api/srv_info", new HttpStatsHandler(ServerStats));
            _mainLoop.Start();
        }

        /// <summary>
        /// Stops the listener and waits for the main processing loop to terminate.
        /// </summary>
        /// <remarks>Call this method to gracefully shut down the listener and ensure that all background
        /// processing has completed before proceeding. This method blocks until the main loop has fully
        /// stopped.</remarks>
        public void Stop()
        {
            _listener?.Stop();
            _mainLoop?.Join();
        }

        private void MainLoop()
        {
            _listener?.Start();
            _logger.Key("MainLoop").T("Listening on port", _port).Flush();

            try
            {
                while (true)
                {
                    TcpClient? tcpClient = _listener?.AcceptTcpClient();

                    if (tcpClient == null)
                    {
                        _logger.Key("MainLoop").T("Error", "Failed to accept TCP client. TcpClient is null.").Flush();
                        continue;
                    }

                    if (_router == null)
                    {
                        _logger.Key("MainLoop").T("Error", "Request router is null. Cannot process incoming requests.").Flush();
                        tcpClient.Close();
                        continue;
                    }

                    ServerStats.ConnectionsCount++;
                    RestEndPoint.HttpClient client = new RestEndPoint.HttpClient(tcpClient, _router);
                    client.StatsCollector = ServerStats;
                    _logger.T("Starting client", client.ClientId).Flush();
                    client.Start();
                }
            }
            catch (Exception e)
            {
                _logger.Key("Error").T("Message", e.Message).Flush();
            }
        }
    }
}
