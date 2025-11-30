using System.Text.Json.Serialization;

namespace Auth33.Dto;

public class RegisterResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
}