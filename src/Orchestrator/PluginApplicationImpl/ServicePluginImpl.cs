using PluginApi;
using PluginApi.Logging;
using PluginApi.Rest;
using Service.Logger;

namespace Service.PluginImpl
{
    internal class ServicePluginImpl : IApplication
    {
        private IPlugin _plugin;

        /// <summary>
        /// Plugin logger
        /// </summary>
        public ILogger Logger { get; }

        /// <summary>
        /// REST API instance for handling HTTP requests and responses.
        /// </summary>
        public IRestApi RestApi { get; internal set; }

        public IEnvironment Environment { get; internal set; }

        public ServicePluginImpl(IPlugin plugin, IRestApi restApi)
        {
            _plugin = plugin;
            string pluginName = _plugin?.Name ?? _plugin.GetType().Name;
            Logger = LoggerFactory.Instance.CreateLogger(pluginName);
            RestApi = restApi;
            Environment = ServiceEnvironment.Instance;
        }
    }
}
