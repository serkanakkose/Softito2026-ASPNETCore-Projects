using System.ComponentModel.DataAnnotations;

namespace ProjectInterfaceORM.ViewModels
{
    public class VerifyEmailViewModel
    {
        [Required(ErrorMessage = "Email zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir email giriniz")]
        public string Email { get; set; } = string.Empty;
    }
}
