using System.Text.Json.Serialization;

namespace NpcFileManagerPlugin
{
    public class ActivityOfTheDay
    {
        [JsonPropertyName("items")]
        public DownloadedItem[]? Items { get; set; }

        [JsonPropertyName("date")]
        public DateTime Date { get; set; }
    }

    public class DownloadedItem
    {
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("compact_image_url")]
        public string? CompactImageUrl { get; set; }

        [JsonPropertyName("full_image_url")]
        public string? FullImageUrl { get; set; }

        [JsonPropertyName("path_on_disk")]
        public string? PathOnDisk { get; set; }

        [JsonPropertyName("guid")]
        public string? Guid { get; private set; }

        public DownloadedItem()
        {
            Guid = System.Guid.NewGuid().ToString();
        }
    }
}
