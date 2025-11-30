using System.ComponentModel.DataAnnotations;
using Auth33.Services;

namespace Auth33.System.DataAnnotations;

public class UniqueEmail : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value == null)
        {
            return ValidationResult.Success;
        }

        var email = value.ToString();
        
        var authService = (IAuthService)validationContext.GetService(typeof(IAuthService));
        
        if (authService == null)
        {
            return ValidationResult.Success;
        }
        
        var emailExists = authService.CheckEmailExists(email).GetAwaiter().GetResult();
        
        if (emailExists)
        {
            return new ValidationResult("already exists!");
        }

        return ValidationResult.Success;
    }
}