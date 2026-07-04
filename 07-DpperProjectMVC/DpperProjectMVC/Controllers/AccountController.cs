using System.Security.Claims;
using DpperProjectMVC.Data;
using DpperProjectMVC.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace DpperProjectMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthRepository _auth;
        private readonly ILogger<AccountController> _logger;

        public AccountController(AuthRepository auth, ILogger<AccountController> logger)
        {
            _auth = auth;
            _logger = logger;
        }

        [HttpGet] public IActionResult Login() => View();

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _auth.GetByEmail(model.Email);
            if (user == null || !_auth.VerifyPassword(user, model.Password))
            {
                ModelState.AddModelError("", "Email veya parola hatalı");
                return View(model);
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
                IsPersistent = model.RememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            };
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity), props);

            _logger.LogInformation("Kullanıcı giriş yaptı: {Email}", model.Email);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet] public IActionResult Register() => View();

        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var (ok, msg) = _auth.Register(model.Email, model.FullName, model.Password, "User");
            if (!ok)
            {
                ModelState.AddModelError("", msg);
                return View(model);
            }
            return RedirectToAction("Login");
        }

        [HttpGet] public IActionResult VerifyEmail() => View();

        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult VerifyEmail(VerifyEmailViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = _auth.GetByEmail(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Bu email ile kayıtlı kullanıcı bulunamadı");
                return View(model);
            }
            return RedirectToAction("ChangePassword", new { email = user.Email });
        }

        [HttpGet]
        public IActionResult ChangePassword(string email)
        {
            if (string.IsNullOrEmpty(email)) return RedirectToAction("VerifyEmail");
            return View(new ChangePasswordViewModel { Email = email });
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var ok = _auth.ChangePassword(model.Email, model.NewPassword);
            if (!ok)
            {
                ModelState.AddModelError("", "Parola güncellenemedi");
                return View(model);
            }
            return RedirectToAction("Login");
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied() => View();
    }
}
