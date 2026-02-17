using System.ComponentModel.DataAnnotations;

namespace BlazorAppInputValidation.Validations
{
    public class BankBicValidator : ValidationAttribute
    {
        override protected ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is string bic)
            {
                return BicValidator.ValidateBic(bic);
            }

            return ValidationResult.Success;
        }
    }
}
