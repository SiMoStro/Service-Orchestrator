namespace PluginApi.Rest
{
    /// <summary>
    /// Interface to the REST API
    /// </summary>
    public interface IRestApi
    {
        /// <summary>
        /// Gets or sets the magic header.
        /// </summary>
        string? MagicHeader { get; set; }

        /// <summary>
        /// Registers a request handler for the specified HTTP method and request path.
        /// </summary>
        /// <param name="method">The HTTP method verb to match (for example, "GET" or "POST").</param>
        /// <param name="path">The request path or route template to match; may include parameter placeholders.<br />
        /// Example: "/io/check_filesystem"</param>
        /// <param name="handler">Handler instance.</param>
        void Register(string method, string path, IRestHandler handler);
    }
}
