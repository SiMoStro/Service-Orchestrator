namespace ServicePlugin
{
    /// <summary>
    /// Interface representing the environment, providing access to application-specific settings and configurations.
    /// </summary>
    public interface IEnvironment
    {
        /// <summary>
        /// Gets the working directory path for the application.
        /// </summary>
        string WorkingDirectory { get; }

        /// <summary>
        /// Gets the port number for the REST API.
        /// </summary>
        int RestApiPort { get; }

        /// <summary>
        /// Gets the preferred address for the application to bind to.
        /// </summary>
        string InternalAddress { get; }

        /// <summary>
        /// Gets the URL address (external)for the application.
        /// </summary>
        string UrlAddress { get; }

        /// <summary>
        /// Gets the directory path for NPC service data or resources.
        /// </summary>
        string NpcDirectory { get; }
    }
}
