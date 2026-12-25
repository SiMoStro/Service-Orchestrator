using PluginApi;
using PluginApi.Logging;
using Service.Logger;
using ServiceOrchestrator;
using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;

namespace Service
{
    internal class ServiceEnvironment : IEnvironment
    {
        private const string ConfigName = "ServiceConfig.json";

        private ServiceConfiguration _config;

        private DirectoryInfo _wrkDirInfo;

        private ILogger _logger;

        #region Singleton

        private static readonly Lazy<ServiceEnvironment> lazy = new Lazy<ServiceEnvironment>(() => new ServiceEnvironment());

        public static ServiceEnvironment Instance { get { return lazy.Value; } }

        /// <summary>
        /// Constructor
        /// </summary>
        private ServiceEnvironment()
        {
           
        }

        #endregion

        /// <summary>
        /// The application working directory
        /// </summary>
        public string WorkingDirectory { get; set; }

        /// <summary>
        /// The Rest API port, default is 8080
        /// </summary>
        public int RestApiPort
        { 
            get => _config.RestApiPort;
            set => _config.RestApiPort = value;
        }

        public string InternalAddress 
        { 
            get => _config.InternalAddress ?? "127.0.0.1";
            set => _config.InternalAddress = value;
        }

        public string UrlAddress
        {
            get => _config.UrlAddress ?? "http://superluigi.ddns.net";
            set => _config.UrlAddress = value;
        }

        public string NpcDirectory 
        { 
            get => _config.NpcDirectory ?? string.Empty;
            set => _config.NpcDirectory = value;
        }

        public string PluginsPath
        {
            get => _config.PluginsDirectory ?? ".\\bin\\plugins";
            set => _config.PluginsDirectory = value;
        }

        public string ConfigPath
        {
            get => Path.Combine(WorkingDirectory, ConfigName);
        }

        internal string MagicHeader => _config.MagicHeader;

        /// <summary>
        /// Initializes the application Warking Directory, based on the application name.
        /// </summary>
        /// <param name="appName">The application name, used to initialize the application working directory</param>
        internal void SetApplicationName(string appName)
        {
            WorkingDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), appName);
            _wrkDirInfo = new DirectoryInfo(WorkingDirectory);
            if (!_wrkDirInfo.Exists)
            {
                _wrkDirInfo.Create();
            }
        }

        /// <summary>
        /// Initializes the service environment and loads its configuration.
        /// </summary>
        /// <remarks>Creates the working directory and a default configuration file when the configuration
        /// file does not exist.</remarks>
        /// <returns><see langword="true"/> when the configuration is loaded successfully; otherwise, <see langword="false"/>.</returns>
        internal bool Initialize()
        {
            _logger = LoggerFactory.Instance.CreateLogger("ServiceEnvironment");

            _config = TryReadConfiguration();
            if (_config == null)
            {
                _config = ServiceConfiguration.GetDummy();
                WriteConfiguration(_config);
                _logger.T("Failed to load configuration. Created default configuration.", ConfigPath).Flush();
                return false;
            }

            _logger.T("Configuration loaded from file.", ConfigPath).Flush();
            _logger.T("REST API port", Instance.RestApiPort).Flush();
            _logger.T("Address", Instance.InternalAddress).Flush();
            _logger.T("URL", Instance.UrlAddress).Flush();
            _logger.T("NPC directory", Instance.NpcDirectory).Flush();
            _logger.T("Plugins directory", Instance.PluginsPath).Flush();
            return true;
        }

        private void WriteConfiguration(ServiceConfiguration config)
        {
            if (File.Exists(ConfigPath))
            {
                File.Delete(ConfigPath);
            }
            File.WriteAllText(ConfigPath, config.ToJson());
        }

        private ServiceConfiguration TryReadConfiguration()
        {
            if (!File.Exists(ConfigPath))
            {
                _logger.T($"Configuration not found", ConfigPath).Flush();
                return null;
            }

            string json = File.ReadAllText(ConfigPath);
            ServiceConfiguration config = ServiceConfiguration.FromJson(json);
            if (config.ErrorMessage != string.Empty)
            {
                _logger.T("Error loading configuration: " + config.ErrorMessage, ConfigPath).Flush();
                return null;
            }
            return config;
        }
    }
}
