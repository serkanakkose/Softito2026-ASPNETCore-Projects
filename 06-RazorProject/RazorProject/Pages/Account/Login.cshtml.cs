using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorProject.Data;

namespace RazorProject.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly AuthService _auth;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(AuthService auth, ILogger<LoginModel> logger)
        {
            _auth = auth;
            _logger = logger;
        }

        [BindProperty]
        public LoginInput Input { get; set; } = new();

        public class LoginInput
        {
            [Required(ErrorMessage = "Email zorunludur")]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Parola zorunludur")]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;

            [Display(Name = "Beni Hatırla")]
            public bool RememberMe { get; set; }
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var user = _auth.GetByEmail(Input.Email);
            if (user == null || !_auth.VerifyPassword(user, Input.Password))
            {
                ModelState.AddModelError("", "Email veya parola hatalı");
                return Page();
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.Email),
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new("FullName", user.FullName),
                new(ClaimTypes.Role, user.Role)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var props = new AuthenticationProperties
            {
                IsPersistent = Input.RememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            };
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity), props);

            _logger.LogInformation("Kullanıcı giriş yaptı: {Email}", Input.Email);
            return RedirectToPage("/Index");
        }
    }
}
