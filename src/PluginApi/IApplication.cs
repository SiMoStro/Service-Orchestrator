using Service.Rest;
using Service.Api;
using ServicePlugin;

namespace Service
{
    /// <summary>
    /// Interface representing the application, providing access to logging and REST API functionalities to the plugin.
    /// </summary>
    public interface IApplication
    {
        /// <summary>
        /// Gets the logger instance for logging messages and events.
        /// </summary>
        ILogger Logger { get; }

        /// <summary>
        /// Gets the REST API instance for handling HTTP requests and responses.
        /// </summary>
        IRestApi RestApi { get; }

        /// <summary>
        /// Gets the environment instance for accessing application-specific settings and configurations.
        /// </summary>
        IEnvironment Environment { get; }
    }
}
