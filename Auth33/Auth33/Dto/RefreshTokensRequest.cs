using System.Text.Json.Serialization;

namespace Auth33.Dto;

public class RefreshTokensRequest
{
    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; set; } = string.Empty;
}