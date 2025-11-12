using System.ComponentModel.DataAnnotations;

namespace PharmacyApp.Models
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Моля, въведете име.")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Моля, въведете имейл.")]
        [EmailAddress(ErrorMessage = "Невалиден имейл адрес.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Моля, въведете адрес.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Изберете начин на плащане.")]
        public string PaymentMethod { get; set; }
    }
}
