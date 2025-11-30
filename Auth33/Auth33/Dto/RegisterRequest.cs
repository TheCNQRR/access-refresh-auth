using System.ComponentModel.DataAnnotations;
using Auth33.System.DataAnnotations;

namespace Auth33.Dto;

public class RegisterRequest
{
    [Required]
    [RegularExpression(@"^(?:[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+)*|\""""(?:(?:\\[\x01-\x09\x0b\x0c\x0e-\x7f])|[^\""""])*\"""")@(?:(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z]{2,}|(?:\[(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?|[a-zA-Z0-9-]*[a-zA-Z0-9]:+(?:[\x01-\x08\x0b\x0c\x0e-\x7f])+)\]))$")]
    [UniqueEmail]
    public string Email { get; set; }
    [Required]
    [MinLength(8)]
    [PasswordValidation]
    public string Password { get; set; }
    [Required]
    [RoleValidation]
    public string Role { get; set; }
}