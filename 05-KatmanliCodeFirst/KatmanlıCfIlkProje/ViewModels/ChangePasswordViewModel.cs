using System.ComponentModel.DataAnnotations;

namespace KatmanlıCfIlkProje.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni parola zorunludur")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalı")]
        [Display(Name = "Yeni Parola")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parola tekrarı zorunludur")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "Parolalar eşleşmiyor")]
        [Display(Name = "Parola Tekrarı")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
