using System.Text.Json.Serialization;

namespace ManageEventBackend.DTOs
{
    public class ErrorResponse
    {
        [JsonPropertyName("message")]
        public string Message { get; set; } = null!;

        [JsonPropertyName("error")]
        public string Error { get; set; } = null!;

        public ErrorResponse(string message, string error)
        {
            Message = message;
            Error = error;
        }
    }
}

