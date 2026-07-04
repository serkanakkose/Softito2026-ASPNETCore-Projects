using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorProject.Data;

namespace RazorProject.Pages.Account
{
    public class ChangePasswordModel : PageModel
    {
        private readonly AuthService _auth;
        public ChangePasswordModel(AuthService auth) { _auth = auth; }

        [BindProperty]
        public ChangeInput Input { get; set; } = new();

        public class ChangeInput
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

        public IActionResult OnGet(string? email)
        {
            if (string.IsNullOrEmpty(email)) return RedirectToPage("VerifyEmail");
            Input.Email = email;
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();
            var ok = _auth.ChangePassword(Input.Email, Input.NewPassword);
            if (!ok) { ModelState.AddModelError("", "Parola güncellenemedi"); return Page(); }
            return RedirectToPage("Login");
        }
    }
}
