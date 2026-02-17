using BlazorAppInputValidation.Validations;

namespace BlazorAppInputValidation.Models
{
    public class FormModel
    {
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Field 1 is required.")]
        public string? Field1 { get; set; } = "1";

        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Field 2 is required.")]
        public string? Field2 { get; set; } = "2";

        [BankBicValidator]
        public string? Field3 { get; set; } = "";
    }
}
