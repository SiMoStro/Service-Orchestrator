using System.Text.Json;
using System.Text.Json.Serialization;

namespace ServiceOrchestrator
{
    /// <summary>
    /// Represents the configuration for the service, including settings such as the REST API port.
    /// </summary>
    internal class ServiceConfiguration
    {
        /// <summary>
        /// Gets or sets the port number for the REST API.
        /// </summary>
        [JsonPropertyName("restApiPort")]
        public int RestApiPort { get; set; }

        /// <summary>
        /// Preferred IP address for the service to bind to. If not specified, defaults to "127.0.0.1".
        /// </summary>
        [JsonPropertyName("internal_address")]
        public string? InternalAddress { get; set; }

        /// <summary>
        /// Preferred external URL for the service.
        /// </summary>
        [JsonPropertyName("url_address")]
        public string? UrlAddress { get; set; }

        /// <summary>
        /// Gets or sets the directory path for NPC service data or resources.
        /// </summary>
        [JsonPropertyName("npcDirectory")]
        public string? NpcDirectory { get; set; }

        /// <summary>
        /// Gets or sets the directory containing plugins.
        /// </summary>
        [JsonPropertyName("pluginsDirectory")]
        public string? PluginsDirectory { get; set; }

        /// <summary>
        /// Gets or sets the magic header value.
        /// </summary>
        [JsonPropertyName("magicHeader")]
        public string MagicHeader { get; set; } = string.Empty;

        [JsonIgnore]
        internal string ErrorMessage { get; set; } = string.Empty;

        /// <summary>
        /// Returns a dummy configuration with default values.
        /// </summary>
        /// <returns>Dummy configuration</returns>
        internal static ServiceConfiguration GetDummy()
        {
            return new ServiceConfiguration
            {
                RestApiPort = 5000, 
                InternalAddress = "127.0.0.1",
                UrlAddress = "http://superluigi.ddns.net",
                NpcDirectory = null,
                PluginsDirectory = ".\\bin\\plugins"
            };
        }

        /// <summary>
        /// Returns the JSON representation of the configuration.
        /// </summary>
        /// <returns>JSON string</returns>
        public string ToJson()
        {
            return JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        }

        /// <summary>
        /// Creates a ServiceConfiguration instance from a JSON string.
        /// </summary>
        /// <param name="json">JSON string</param>
        /// <returns>ServiceConfiguration instance</returns>
        internal static ServiceConfiguration FromJson(string json)
        {
            ServiceConfiguration? conf = JsonSerializer.Deserialize<ServiceConfiguration>(json);
            if (conf == null)
            {
                conf = GetDummy();
                conf.ErrorMessage = "Failed to deserialize configuration from JSON.";
            }
            return conf;
        }
    }
}
