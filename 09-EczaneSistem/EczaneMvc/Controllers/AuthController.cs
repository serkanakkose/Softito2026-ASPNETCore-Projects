using System.Security.Claims;
using System.Text;
using EczaneMvc.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EczaneMvc.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _http;

        public AuthController(IHttpClientFactory http) { _http = http; }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(Kullanici model)
        {
            if (string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Sifre))
            {
                ViewBag.Hata = "Email ve şifre zorunludur";
                return View(model);
            }

            using var client = _http.CreateClient("EczaneApi");
            var content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("api/Auth/Login", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Hata = "Email veya şifre hatalı";
                return View(model);
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            var user = JsonConvert.DeserializeObject<Kullanici>(responseBody);
            if (user == null)
            {
                ViewBag.Hata = "Beklenmedik hata";
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.AdSoyad ?? user.Email ?? ""),
                new Claim(ClaimTypes.Email, user.Email ?? "")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8) });

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Kullanici model)
        {
            if (string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Sifre) || string.IsNullOrEmpty(model.AdSoyad))
            {
                ViewBag.Hata = "Tüm alanlar zorunludur";
                return View(model);
            }

            using var client = _http.CreateClient("EczaneApi");
            var content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("api/Auth/Register", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Login");

            ViewBag.Hata = "Bu email zaten kullanılıyor olabilir";
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
