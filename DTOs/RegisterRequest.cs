using System.Text.Json.Serialization;

namespace ManageEventBackend.DTOs
{
    public class RegisterRequest
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = null!;

        [JsonPropertyName("email")]
        public string Email { get; set; } = null!;

        [JsonPropertyName("password")]
        public string Password { get; set; } = null!;

        [JsonPropertyName("adminCode")]
        public string? AdminCode { get; set; }
    }
}

