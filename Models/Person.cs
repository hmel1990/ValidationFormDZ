using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ValidationFormDZ.Models
{
    public class Person
    {
        [ValidateNever]
        public bool TermsOfService { get; set; }
        
        [CreditCard]
        public string? CreditCardNumber { get; set; }
        
        [Required]
        public string?Password { get; set; }
        
        [Required]
        [Compare ("Password")]
        public string?ConfirmPassword { get; set; }
        
        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [DataType(DataType.PhoneNumber)]
        public string PhoneNumber { get; set; }

        [Range (18, 100)]
        public int Age { get; set; }

        [RegularExpression(@"^\w+$")]
        [Required]
        [StringLength(20)]
        [Remote(action: "IsUserNamelInUse", controller: "Home", ErrorMessage = "E-mail адрес уже используется")]
        public string? UserName { get; set; }

        [Url]
        public string? Website { get; set; }

        [CustomValidation(typeof(TermsOfUseValidator), "IsVisibleValidator")]
        public bool TermsOfUse { get; set; }
    }
}
