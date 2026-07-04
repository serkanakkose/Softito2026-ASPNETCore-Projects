using System.ComponentModel.DataAnnotations;

namespace ProjectInterfaceORM.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni parola zorunludur")]
        [DataType(DataType.Password)]
        [StringLength(40, MinimumLength = 6, ErrorMessage = "Parola en az 6 karakter olmalı")]
        [Display(Name = "Yeni Parola")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni parola tekrarı zorunludur")]
        [DataType(DataType.Password)]
        [Display(Name = "Yeni Parola Tekrar")]
        [Compare("NewPassword", ErrorMessage = "Parolalar eşleşmiyor")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
