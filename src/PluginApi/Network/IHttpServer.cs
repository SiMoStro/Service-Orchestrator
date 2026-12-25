using PluginApi.Rest;

namespace PluginApi.Network
{
    /// <summary>
    /// Represents an HTTP server that listens for and processes HTTP requests.
    /// </summary>
    /// <remarks>Implementations manage listener lifecycle and request dispatching, and are expected to
    /// support concurrent request handling and graceful shutdown. Register implementations via dependency injection and
    /// avoid blocking I/O on thread-pool threads.</remarks>
    public interface IHttpServer
    {
        /// <summary>
        /// Accessor for the REST API endpoint associated with this HTTP server.
        /// </summary>
        IRestApi RestEndpoint { get; }

        /// <summary>
        /// Gets the HTTP server statistics.
        /// </summary>
        IHttpServerStatistics Statistics { get; }

        /// <summary>
        /// Starts the component, performing required initialization and transitioning it to an active running state.
        /// </summary>
        /// <remarks>Implementations should perform minimal blocking work and surface failures via
        /// exceptions. Concrete implementations must document thread-safety, lifecycle semantics, and whether repeated
        /// calls are idempotent or result in an exception.</remarks>
        void Start();

        /// <summary>
        /// Stops the component's operation and transitions it to an inactive state.
        /// </summary>
        /// <remarks>Implementations should be idempotent and safe to call multiple times. After stopping,
        /// the component must not accept new requests; resources may be released or retained depending on the
        /// implementation and whether a subsequent start is supported.</remarks>
        void Stop();
    }
}
