using System.Text;
using EczaneMvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EczaneMvc.Controllers
{
    [Authorize]
    public class UreticiController : Controller
    {
        private readonly IHttpClientFactory _http;
        public UreticiController(IHttpClientFactory http) { _http = http; }

        public async Task<IActionResult> Index(string? aramaKelimesi)
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync("api/Uretici/GetAll");
            var list = new List<Uretici>();
            if (response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                list = JsonConvert.DeserializeObject<List<Uretici>>(body) ?? new();
            }

            if (!string.IsNullOrWhiteSpace(aramaKelimesi))
            {
                list = list.Where(x =>
                    (x.Ad ?? "").Contains(aramaKelimesi, StringComparison.OrdinalIgnoreCase) ||
                    (x.Ulke ?? "").Contains(aramaKelimesi, StringComparison.OrdinalIgnoreCase)).ToList();
                ViewBag.Arama = aramaKelimesi;
            }

            return View(list);
        }

        [HttpGet] public IActionResult Create() => View();

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Uretici u)
        {
            if (!ModelState.IsValid) return View(u);
            using var client = _http.CreateClient("EczaneApi");
            var content = new StringContent(JsonConvert.SerializeObject(u), Encoding.UTF8, "application/json");
            await client.PostAsync("api/Uretici/Add", content);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync($"api/Uretici/GetById/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();
            var body = await response.Content.ReadAsStringAsync();
            return View(JsonConvert.DeserializeObject<Uretici>(body));
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Uretici u)
        {
            if (!ModelState.IsValid) return View(u);
            using var client = _http.CreateClient("EczaneApi");
            var content = new StringContent(JsonConvert.SerializeObject(u), Encoding.UTF8, "application/json");
            await client.PutAsync("api/Uretici/Update", content);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync($"api/Uretici/GetById/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();
            var body = await response.Content.ReadAsStringAsync();
            return View(JsonConvert.DeserializeObject<Uretici>(body));
        }

        [HttpPost, ActionName("Delete")] [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            using var client = _http.CreateClient("EczaneApi");
            await client.DeleteAsync($"api/Uretici/Delete/{id}");
            return RedirectToAction("Index");
        }
    }
}
