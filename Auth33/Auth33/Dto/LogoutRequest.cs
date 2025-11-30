using System.Text.Json.Serialization;

namespace Auth33.Dto;

public class LogoutRequest
{
    [JsonPropertyName("refresh_token")]
    public string RefreshToken { get; set; } = string.Empty;
}