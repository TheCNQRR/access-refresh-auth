using System.ComponentModel.DataAnnotations;

namespace Auth33.System.DataAnnotations;

public class PasswordValidation : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value == null)
        {
            return ValidationResult.Success;
        }

        var password = value.ToString();
        
        var hasDigit = password.Any(char.IsDigit);
        var hasLetter = password.Any(char.IsLetter);

        if (!hasDigit || !hasLetter)
        {
            return new ValidationResult("invalid password format!");
        }

        return ValidationResult.Success;
    }
}