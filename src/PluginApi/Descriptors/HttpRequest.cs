using System.Collections.Generic;
using System.Linq;

namespace Service.Descriptors
{
    /// <summary>
    /// HTTP Request descriptor class that encapsulates the details of an incoming HTTP request, including the method, path, headers, body, and content length. This class is used to represent the request data in a structured format that can be easily processed by request handlers registered with the REST API endpoint.
    /// </summary>
    public sealed class HttpRequest
    {
        public bool Error { get; set; }

        /// <summary>
        /// Method of the HTTP request (e.g., "GET", "POST", "PUT", "DELETE"). This property is set internally by the HTTP server when parsing incoming requests and is used by the request router to determine which handler to invoke based on the method and path.
        /// </summary>
        public string Method { get; set; } = "";

        /// <summary>
        /// Path of the resource or file; empty when unset.
        /// </summary>
        /// <remarks>Setter is internal, allowing only internal modification while external callers can
        /// read the value.</remarks>
        public string Path { get; set; } = "";

        /// <summary>
        /// The message body.
        /// </summary>
        /// <remarks>Set internally (internal setter). Initialized to an empty string; never
        /// null.</remarks>
        public string Body { get; set; } = "";

        /// <summary>
        /// Gets a dictionary of header name/value pairs.
        /// </summary>
        /// <remarks>The property has a private setter; the returned Dictionary<string, string> instance
        /// is mutable so callers can add, update, or remove entries. Do not assume thread-safety; synchronize access if
        /// the dictionary is shared across threads.</remarks>
        public Dictionary<string, string> Headers { get; private set; }

        /// <summary>
        /// Gets the length of the content, in bytes.
        /// </summary>
        /// <remarks>The setter is internal; the value represents the content length in bytes and can only
        /// be modified within the assembly.</remarks>
        public int ContentLength { get; set; }

        /// <summary>
        /// The endpoint of the request, which is the full URL or URI that the client is trying to access. This property is set internally by the HTTP server when parsing incoming requests and can be used by request handlers to determine the specific resource being requested.
        /// </summary>
        public string EndPoint { get; set; }

        public string ClientId { get; set; }
        
        public bool ContainsEmptyLine { get; set; }

        public HttpRequest()
        {
            Headers = new Dictionary<string, string>();
        }

        public string Stats()
        {
            return $"Method: {Method}, Path: {Path}, ContentLength: {ContentLength}, Headers: {Headers.Count}, Body Length: {Body.Length}";
        }

        public string PrintHeaders()
        {
            return $"Headers: {string.Join(", ", Headers.Select(kvp => $"{kvp.Key}: {kvp.Value}"))}";
        }
    }
}
