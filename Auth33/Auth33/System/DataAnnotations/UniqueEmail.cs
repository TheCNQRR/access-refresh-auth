using System.ComponentModel.DataAnnotations;
using Auth33.Data.Repository;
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
        
        var authRepository = (IAuthRepository)validationContext.GetService(typeof(IAuthRepository));
        
        if (authRepository == null)
        {
            return ValidationResult.Success;
        }
        
        var emailExists = authRepository.CheckEmailExists(email).GetAwaiter().GetResult();
        
        if (emailExists)
        {
            return new ValidationResult("already exists!");
        }

        return ValidationResult.Success;
    }
}