using System.ComponentModel.DataAnnotations;

namespace Auth33.Dto;

public class LoginRequest
{
    [Required]
    public string Email { get; set; }
    [Required]
    public string Password { get; set; }
}