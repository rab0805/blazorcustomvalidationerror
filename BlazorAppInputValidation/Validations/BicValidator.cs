using System.ComponentModel.DataAnnotations;

namespace BlazorAppInputValidation.Validations
{
    
    public static class BicValidator
    {
        private const string BIC_REGEX = @"[A-Z]{4}([A-Z]{2})[A-Z0-9]{2}([A-Z0-9]{3})?$";

        public static ValidationResult? ValidateBic(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return new ValidationResult("BIC is verplicht.");
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(value, BIC_REGEX))
            {
                return new ValidationResult("De ingevoerde BIC is ongeldig.");
            }

            return ValidationResult.Success;
        }
    }
}
