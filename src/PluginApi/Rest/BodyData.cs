using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Service.Rest
{
    public class BodyData
    {
        private static JsonSerializerOptions _options;

        /// <summary>
        /// Gets or sets the version of the body data.
        /// </summary>
        [JsonPropertyName("version")]
        public int Version { get; set; }

        /// <summary>
        /// Gets or sets the timestamp of the body data.
        /// </summary>
        [JsonPropertyName("time")]
        public DateTime Time { get; set; }

        /// <summary>
        /// Gets or sets the key-value pairs of the body data.
        /// </summary>
        [JsonPropertyName("values")]
        public Dictionary<string, string> Values { get; set; }

        static BodyData()
        {
            _options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyData"/> class with default values.
        /// </summary>
        public BodyData()
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            Time = DateTime.Now;
            Version = 1;
            Values = new Dictionary<string, string>();
        }

        /// <summary>
        /// Deserializes a JSON string into a <see cref="BodyData"/> object.
        /// </summary>
        /// <param name="json">The JSON string to deserialize.</param>
        /// <returns>The deserialized <see cref="BodyData"/> object, or null if deserialization fails.</returns>
        public static BodyData FromString(string json)
        {
            BodyData? retVal;
            try
            {
                retVal = JsonSerializer.Deserialize<BodyData>(json);
            }
            catch (Exception e)
            {
                retVal = null;
            }

            return retVal;
        }

        /// <summary>
        /// Serializes a <see cref="BodyData"/> object into a JSON string.
        /// </summary>
        /// <param name="bodyData">The <see cref="BodyData"/> object to serialize.</param>
        /// <returns>The JSON string representing the serialized object.</returns>
        public string ToJson()
        {
            return JsonSerializer.Serialize(this, _options);
        }
    }
}
