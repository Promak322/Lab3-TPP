using System.Text.Json.Serialization;

namespace WebApiTests
{
    public class RandomDogResponse
    {
        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;

        [JsonPropertyName("fileSizeBytes")]
        public long FileSizeBytes { get; set; }
    }
}