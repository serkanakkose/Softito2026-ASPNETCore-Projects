using System.Text;
using EczaneMvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EczaneMvc.Controllers
{
    [Authorize]
    public class IlacController : Controller
    {
        private readonly IHttpClientFactory _http;
        public IlacController(IHttpClientFactory http) { _http = http; }

        public async Task<IActionResult> Index(string? aramaKelimesi)
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync("api/Ilac/GetAll");
            var list = new List<Ilac>();
            if (response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                list = JsonConvert.DeserializeObject<List<Ilac>>(body) ?? new();
            }

            if (!string.IsNullOrWhiteSpace(aramaKelimesi))
            {
                list = list.Where(x =>
                    (x.Ad ?? "").Contains(aramaKelimesi, StringComparison.OrdinalIgnoreCase) ||
                    (x.Barkod ?? "").Contains(aramaKelimesi, StringComparison.OrdinalIgnoreCase) ||
                    (x.KategoriAd ?? "").Contains(aramaKelimesi, StringComparison.OrdinalIgnoreCase) ||
                    (x.UreticiAd ?? "").Contains(aramaKelimesi, StringComparison.OrdinalIgnoreCase)).ToList();
                ViewBag.Arama = aramaKelimesi;
            }

            return View(list);
        }

        private async Task<(List<Kategori> Kategoriler, List<Uretici> Ureticiler)> LoadDropdowns(HttpClient client)
        {
            var kRes = await client.GetAsync("api/Kategori/GetAll");
            var uRes = await client.GetAsync("api/Uretici/GetAll");
            var kats = JsonConvert.DeserializeObject<List<Kategori>>(await kRes.Content.ReadAsStringAsync()) ?? new();
            var urs = JsonConvert.DeserializeObject<List<Uretici>>(await uRes.Content.ReadAsStringAsync()) ?? new();
            return (kats, urs);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            using var client = _http.CreateClient("EczaneApi");
            var (kats, urs) = await LoadDropdowns(client);
            ViewBag.Kategoriler = kats;
            ViewBag.Ureticiler = urs;
            return View();
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ilac i)
        {
            using var client = _http.CreateClient("EczaneApi");
            if (!ModelState.IsValid)
            {
                var (kats, urs) = await LoadDropdowns(client);
                ViewBag.Kategoriler = kats;
                ViewBag.Ureticiler = urs;
                return View(i);
            }
            var content = new StringContent(JsonConvert.SerializeObject(i), Encoding.UTF8, "application/json");
            await client.PostAsync("api/Ilac/Add", content);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync($"api/Ilac/GetById/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();
            var item = JsonConvert.DeserializeObject<Ilac>(await response.Content.ReadAsStringAsync());

            var (kats, urs) = await LoadDropdowns(client);
            ViewBag.Kategoriler = kats;
            ViewBag.Ureticiler = urs;
            return View(item);
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Ilac i)
        {
            using var client = _http.CreateClient("EczaneApi");
            if (!ModelState.IsValid)
            {
                var (kats, urs) = await LoadDropdowns(client);
                ViewBag.Kategoriler = kats;
                ViewBag.Ureticiler = urs;
                return View(i);
            }
            var content = new StringContent(JsonConvert.SerializeObject(i), Encoding.UTF8, "application/json");
            await client.PutAsync("api/Ilac/Update", content);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync($"api/Ilac/GetById/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();
            var item = JsonConvert.DeserializeObject<Ilac>(await response.Content.ReadAsStringAsync());
            return View(item);
        }

        [HttpPost, ActionName("Delete")] [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            using var client = _http.CreateClient("EczaneApi");
            await client.DeleteAsync($"api/Ilac/Delete/{id}");
            return RedirectToAction("Index");
        }
    }
}
