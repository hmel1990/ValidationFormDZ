using System.ComponentModel.DataAnnotations;

namespace ValidationFormDZ.Models
{
    public class TermsOfUseValidator
    {
        public static ValidationResult IsVisibleValidator(bool value, ValidationContext context)
        {
            if (value) { return ValidationResult.Success; }
            return new ValidationResult("Соглашение о пользовании не принято");
        }
    }
}
