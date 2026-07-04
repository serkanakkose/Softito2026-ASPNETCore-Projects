using System.Text;
using EczaneMvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EczaneMvc.Controllers
{
    [Authorize]
    public class KategoriController : Controller
    {
        private readonly IHttpClientFactory _http;
        public KategoriController(IHttpClientFactory http) { _http = http; }

        public async Task<IActionResult> Index(string? aramaKelimesi)
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync("api/Kategori/GetAll");
            var list = new List<Kategori>();
            if (response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                list = JsonConvert.DeserializeObject<List<Kategori>>(body) ?? new();
            }

            if (!string.IsNullOrWhiteSpace(aramaKelimesi))
            {
                list = list.Where(x =>
                    (x.Ad ?? "").Contains(aramaKelimesi, StringComparison.OrdinalIgnoreCase) ||
                    (x.Aciklama ?? "").Contains(aramaKelimesi, StringComparison.OrdinalIgnoreCase)).ToList();
                ViewBag.Arama = aramaKelimesi;
            }

            return View(list);
        }

        [HttpGet] public IActionResult Create() => View();

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Kategori k)
        {
            if (!ModelState.IsValid) return View(k);
            using var client = _http.CreateClient("EczaneApi");
            var content = new StringContent(JsonConvert.SerializeObject(k), Encoding.UTF8, "application/json");
            await client.PostAsync("api/Kategori/Add", content);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync($"api/Kategori/GetById/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();
            var body = await response.Content.ReadAsStringAsync();
            var item = JsonConvert.DeserializeObject<Kategori>(body);
            return View(item);
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Kategori k)
        {
            if (!ModelState.IsValid) return View(k);
            using var client = _http.CreateClient("EczaneApi");
            var content = new StringContent(JsonConvert.SerializeObject(k), Encoding.UTF8, "application/json");
            await client.PutAsync("api/Kategori/Update", content);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync($"api/Kategori/GetById/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();
            var body = await response.Content.ReadAsStringAsync();
            var item = JsonConvert.DeserializeObject<Kategori>(body);
            return View(item);
        }

        [HttpPost, ActionName("Delete")] [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            using var client = _http.CreateClient("EczaneApi");
            await client.DeleteAsync($"api/Kategori/Delete/{id}");
            return RedirectToAction("Index");
        }
    }
}
