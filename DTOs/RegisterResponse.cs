using System.Text.Json.Serialization;

namespace ManageEventBackend.DTOs
{
    public class RegisterResponse
    {
        [JsonPropertyName("message")]
        public string Message { get; set; } = null!;

        [JsonPropertyName("id")]
        public string Id { get; set; } = null!;

        [JsonPropertyName("name")]
        public string Name { get; set; } = null!;

        [JsonPropertyName("email")]
        public string Email { get; set; } = null!;

        [JsonPropertyName("role")]
        public string Role { get; set; } = null!;

        public RegisterResponse(string message, string id, string name, string email, string role)
        {
            Message = message;
            Id = id;
            Name = name;
            Email = email;
            Role = role;
        }
    }
}

