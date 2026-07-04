using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectInterfaceORM.Models.User;

namespace ProjectInterfaceORM.Areas.User.Controllers
{
    [Area("User")]
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(
            UserManager<AppUser> userManager,
            IWebHostEnvironment env,
            ILogger<ProfileController> logger)
        {
            _userManager = userManager;
            _env = env;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePhoto(IFormFile? file)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            if (user == null) return Challenge();

            if (file != null && file.Length > 0)
            {
                var folder = Path.Combine(_env.WebRootPath, "img", "users");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var fullPath = Path.Combine(folder, fileName);

                using var stream = new FileStream(fullPath, FileMode.Create);
                await file.CopyToAsync(stream);

                user.ProfileImageUrl = $"/img/users/{fileName}";
                await _userManager.UpdateAsync(user);
                _logger.LogInformation("Profil fotosu güncellendi: {UserId}", user.Id);
                TempData["Success"] = "Profil fotosu güncellendi";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
