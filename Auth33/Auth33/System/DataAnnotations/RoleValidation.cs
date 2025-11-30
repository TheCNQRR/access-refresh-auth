using System.ComponentModel.DataAnnotations;

namespace Auth33.System.DataAnnotations;

public class RoleValidation : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value == null)
        {
            return ValidationResult.Success;
        }

        var role = value.ToString();

        if (!(role == "admin" || role == "user" || role == "moderator"))
        {
            return new  ValidationResult("role should be 'admin', 'user' or 'moderator'!");
        }

        return ValidationResult.Success;
    }
}