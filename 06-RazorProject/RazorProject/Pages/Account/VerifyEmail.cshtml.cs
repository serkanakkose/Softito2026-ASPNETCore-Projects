using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorProject.Data;

namespace RazorProject.Pages.Account
{
    public class VerifyEmailModel : PageModel
    {
        private readonly AuthService _auth;
        public VerifyEmailModel(AuthService auth) { _auth = auth; }

        [BindProperty]
        public VerifyInput Input { get; set; } = new();

        public class VerifyInput
        {
            [Required, EmailAddress]
            public string Email { get; set; } = string.Empty;
        }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();
            var user = _auth.GetByEmail(Input.Email);
            if (user == null) { ModelState.AddModelError("", "Kullanıcı bulunamadı"); return Page(); }
            return RedirectToPage("ChangePassword", new { email = user.Email });
        }
    }
}
