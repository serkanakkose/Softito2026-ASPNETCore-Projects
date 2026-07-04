using KatmanlıCfIlkProje.Model;
using KatmanlıCfIlkProje.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace KatmanlıCfIlkProje.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager, ILogger<AccountController> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        [HttpGet] public IActionResult Login() => View();

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null) { ModelState.AddModelError("", "Email veya parola hatalı"); return View(model); }
            var result = await _signInManager.PasswordSignInAsync(user.UserName!, model.Password, model.RememberMe, false);
            if (result.Succeeded) return RedirectToAction("Index", "Home");
            ModelState.AddModelError("", "Email veya parola hatalı");
            return View(model);
        }

        [HttpGet] public IActionResult Register() => View();

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = new AppUser { FullName = model.FullName, Email = model.Email, UserName = model.Email };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "User");
                return RedirectToAction("Login");
            }
            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            return View(model);
        }

        [HttpGet] public IActionResult VerifyEmail() => View();

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyEmail(VerifyEmailViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null) { ModelState.AddModelError("", "Kullanıcı bulunamadı"); return View(model); }
            return RedirectToAction("ChangePassword", new { email = user.Email });
        }

        [HttpGet]
        public IActionResult ChangePassword(string email)
        {
            if (string.IsNullOrEmpty(email)) return RedirectToAction("VerifyEmail");
            return View(new ChangePasswordViewModel { Email = email });
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null) { ModelState.AddModelError("", "Kullanıcı bulunamadı"); return View(model); }
            var rem = await _userManager.RemovePasswordAsync(user);
            if (!rem.Succeeded) { foreach (var e in rem.Errors) ModelState.AddModelError("", e.Description); return View(model); }
            var add = await _userManager.AddPasswordAsync(user, model.NewPassword);
            if (add.Succeeded) return RedirectToAction("Login");
            foreach (var e in add.Errors) ModelState.AddModelError("", e.Description);
            return View(model);
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied() => View();
    }
}
