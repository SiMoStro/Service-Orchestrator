using PluginApi.Logging;
using PluginApi.Network;
using PluginApi.Rest;
using Service;
using Service.Http;
using Service.Logger;

namespace ServiceOrchestrator
{
    /// <summary>
    /// Represents a service orchestrator that manages and coordinates the execution of multiple services.
    /// </summary>
    public class Orchestrator
    {
        private string? _pluginsPath;

        private List<PluginServiceContext>? _loadedContexts;

        private IHttpServer _httpServer;

        internal IRestApi RestApi => _httpServer.RestEndpoint;

        private ILogger _logger;

        public IHttpServerStatistics HttpServerStats => _httpServer.Statistics;

        #region Singleton

        private static readonly Lazy<Orchestrator> lazy = new Lazy<Orchestrator>(() => new Orchestrator());

        public static Orchestrator Instance { get { return lazy.Value; } }

        private Orchestrator()
        {
        }

        #endregion

        public void Initialize()
        {
            ServiceEnvironment.Instance.SetApplicationName("ServiceAggregator");
            
            Logger.Instance.Initialize();
            _logger = LoggerFactory.Instance.CreateLogger("SO");

            ServiceEnvironment.Instance.Initialize();
            InitializePluginsPath();

            _httpServer = HttpServerFactory.Instance.CreateHttpServer(ServiceEnvironment.Instance.InternalAddress, ServiceEnvironment.Instance.RestApiPort);
            _httpServer.RestEndpoint.MagicHeader = ServiceEnvironment.Instance.MagicHeader;
            _httpServer.Start();

            LoadPlugins();
        }

        public void LoadPlugins()
        {
            _loadedContexts = new List<PluginServiceContext>();
            foreach (string file in Directory.EnumerateFiles(_pluginsPath))
            {
                _logger.Key("Plugin load").T("File", file).Flush();
                PluginServiceContext loadContext = new PluginServiceContext(file);
                _loadedContexts.Add(loadContext);
                loadContext.LoadPlugins();
            }
        }

        public void Shutdown()
        {
            _logger.Key("ServiceOrchestrator shutdown").Flush();
            UnloadAllPlugins();
            Logger.Instance.Shutdown();
        }

        public string GetLogFilename()
        {
            return Logger.Instance.LogFilename;
        }

        /// <summary>
        /// Initializes the plugins directory path.
        /// </summary>
        /// <remarks>Uses the configured plugins path when valid, resolves relative paths from the
        /// application base directory, and falls back to the default plugins directory.</remarks>
        private void InitializePluginsPath()
        {
            if (ServiceEnvironment.Instance.PluginsPath == null)
            {
                ServiceEnvironment.Instance.PluginsPath = ".\\bin\\plugins";
            }
            else if (ServiceEnvironment.Instance.PluginsPath.StartsWith("."))
            {
                _pluginsPath = Path.Combine(AppContext.BaseDirectory, ServiceEnvironment.Instance.PluginsPath.Substring(2));
            }
            else if (Directory.Exists(ServiceEnvironment.Instance.PluginsPath))
            {
                _pluginsPath = ServiceEnvironment.Instance.PluginsPath;
            }
            else
            {
                _pluginsPath = Path.Combine(AppContext.BaseDirectory, "bin\\plugins");
            }
        }

        private void UnloadAllPlugins()
        {
            if (_loadedContexts != null)
            {
                foreach (var psc in _loadedContexts)
                {
                    psc.Unload();
                }
            }

            /*
               for (int i = 0; i < 10; i++)
               {
                  GC.Collect();
                  GC.WaitForPendingFinalizers();
                  GC.Collect();
               }
             */
        }
    }
}

