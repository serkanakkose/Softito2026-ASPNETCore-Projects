using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorProject.Data;

namespace RazorProject.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly AuthService _auth;

        public RegisterModel(AuthService auth)
        {
            _auth = auth;
        }

        [BindProperty]
        public RegisterInput Input { get; set; } = new();

        public class RegisterInput
        {
            [Required(ErrorMessage = "Ad Soyad zorunludur")]
            [Display(Name = "Ad Soyad")]
            public string FullName { get; set; } = string.Empty;

            [Required, EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Parola zorunludur")]
            [DataType(DataType.Password)]
            [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalı")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "Parola tekrarı zorunludur")]
            [DataType(DataType.Password)]
            [Compare(nameof(Password), ErrorMessage = "Parolalar eşleşmiyor")]
            [Display(Name = "Parola Tekrarı")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();
            var (ok, msg) = _auth.Register(Input.Email, Input.FullName, Input.Password, "User");
            if (!ok) { ModelState.AddModelError("", msg); return Page(); }
            return RedirectToPage("Login");
        }
    }
}
