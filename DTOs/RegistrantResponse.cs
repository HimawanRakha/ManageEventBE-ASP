using System.Text.Json.Serialization;

namespace ManageEventBackend.DTOs
{
    public class RegistrantResponse
    {
        [JsonPropertyName("userId")]
        public string UserId { get; set; } = null!;

        [JsonPropertyName("name")]
        public string Name { get; set; } = null!;

        [JsonPropertyName("email")]
        public string Email { get; set; } = null!;
    }
}

