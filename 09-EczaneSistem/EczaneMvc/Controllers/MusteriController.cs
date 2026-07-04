using System.Text;
using EczaneMvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EczaneMvc.Controllers
{
    [Authorize]
    public class MusteriController : Controller
    {
        private readonly IHttpClientFactory _http;
        public MusteriController(IHttpClientFactory http) { _http = http; }

        public async Task<IActionResult> Index(string? aramaKelimesi)
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync("api/Musteri/GetAll");
            var list = new List<Musteri>();
            if (response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                list = JsonConvert.DeserializeObject<List<Musteri>>(body) ?? new();
            }

            if (!string.IsNullOrWhiteSpace(aramaKelimesi))
            {
                list = list.Where(x =>
                    (x.AdSoyad ?? "").Contains(aramaKelimesi, StringComparison.OrdinalIgnoreCase) ||
                    (x.Telefon ?? "").Contains(aramaKelimesi) ||
                    (x.Email ?? "").Contains(aramaKelimesi, StringComparison.OrdinalIgnoreCase)).ToList();
                ViewBag.Arama = aramaKelimesi;
            }

            return View(list);
        }

        [HttpGet] public IActionResult Create() => View(new Musteri { DogumTarihi = DateTime.Today });

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Musteri m)
        {
            if (!ModelState.IsValid) return View(m);
            using var client = _http.CreateClient("EczaneApi");
            var content = new StringContent(JsonConvert.SerializeObject(m), Encoding.UTF8, "application/json");
            await client.PostAsync("api/Musteri/Add", content);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync($"api/Musteri/GetById/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();
            return View(JsonConvert.DeserializeObject<Musteri>(await response.Content.ReadAsStringAsync()));
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Musteri m)
        {
            if (!ModelState.IsValid) return View(m);
            using var client = _http.CreateClient("EczaneApi");
            var content = new StringContent(JsonConvert.SerializeObject(m), Encoding.UTF8, "application/json");
            await client.PutAsync("api/Musteri/Update", content);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync($"api/Musteri/GetById/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();
            return View(JsonConvert.DeserializeObject<Musteri>(await response.Content.ReadAsStringAsync()));
        }

        [HttpPost, ActionName("Delete")] [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            using var client = _http.CreateClient("EczaneApi");
            await client.DeleteAsync($"api/Musteri/Delete/{id}");
            return RedirectToAction("Index");
        }
    }
}
