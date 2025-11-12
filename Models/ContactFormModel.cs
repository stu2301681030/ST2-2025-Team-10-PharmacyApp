using System.ComponentModel.DataAnnotations;

namespace PharmacyApp.Models
{
    public class ContactFormModel
    {
        [Required(ErrorMessage = "Моля въведете име")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Моля въведете имейл")]
        [EmailAddress(ErrorMessage = "Невалиден имейл")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Моля въведете съобщение")]
        public string Message { get; set; } = string.Empty;

        
        public string? Phone { get; set; }
    }
}
