using System.Text;
using EczaneMvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EczaneMvc.Controllers
{
    [Authorize]
    public class SatisController : Controller
    {
        private readonly IHttpClientFactory _http;
        public SatisController(IHttpClientFactory http) { _http = http; }

        public async Task<IActionResult> Index(string? aramaKelimesi)
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync("api/Satis/GetAll");
            var list = new List<Satis>();
            if (response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                list = JsonConvert.DeserializeObject<List<Satis>>(body) ?? new();
            }

            if (!string.IsNullOrWhiteSpace(aramaKelimesi))
            {
                list = list.Where(x =>
                    (x.IlacAd ?? "").Contains(aramaKelimesi, StringComparison.OrdinalIgnoreCase) ||
                    (x.MusteriAd ?? "").Contains(aramaKelimesi, StringComparison.OrdinalIgnoreCase)).ToList();
                ViewBag.Arama = aramaKelimesi;
            }

            return View(list);
        }

        private async Task<(List<Ilac> Ilaclar, List<Musteri> Musteriler)> LoadDropdowns(HttpClient client)
        {
            var iRes = await client.GetAsync("api/Ilac/GetAll");
            var mRes = await client.GetAsync("api/Musteri/GetAll");
            var ilaclar = JsonConvert.DeserializeObject<List<Ilac>>(await iRes.Content.ReadAsStringAsync()) ?? new();
            var musteriler = JsonConvert.DeserializeObject<List<Musteri>>(await mRes.Content.ReadAsStringAsync()) ?? new();
            return (ilaclar, musteriler);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            using var client = _http.CreateClient("EczaneApi");
            var (ilaclar, musteriler) = await LoadDropdowns(client);
            ViewBag.Ilaclar = ilaclar;
            ViewBag.Musteriler = musteriler;
            return View(new Satis { SatisTarihi = DateTime.Now, Adet = 1 });
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Satis s)
        {
            using var client = _http.CreateClient("EczaneApi");
            if (!ModelState.IsValid)
            {
                var (ilaclar, musteriler) = await LoadDropdowns(client);
                ViewBag.Ilaclar = ilaclar;
                ViewBag.Musteriler = musteriler;
                return View(s);
            }
            var content = new StringContent(JsonConvert.SerializeObject(s), Encoding.UTF8, "application/json");
            await client.PostAsync("api/Satis/Add", content);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync($"api/Satis/GetById/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();
            var item = JsonConvert.DeserializeObject<Satis>(await response.Content.ReadAsStringAsync());

            var (ilaclar, musteriler) = await LoadDropdowns(client);
            ViewBag.Ilaclar = ilaclar;
            ViewBag.Musteriler = musteriler;
            return View(item);
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Satis s)
        {
            using var client = _http.CreateClient("EczaneApi");
            if (!ModelState.IsValid)
            {
                var (ilaclar, musteriler) = await LoadDropdowns(client);
                ViewBag.Ilaclar = ilaclar;
                ViewBag.Musteriler = musteriler;
                return View(s);
            }
            var content = new StringContent(JsonConvert.SerializeObject(s), Encoding.UTF8, "application/json");
            await client.PutAsync("api/Satis/Update", content);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync($"api/Satis/GetById/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();
            return View(JsonConvert.DeserializeObject<Satis>(await response.Content.ReadAsStringAsync()));
        }

        [HttpPost, ActionName("Delete")] [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            using var client = _http.CreateClient("EczaneApi");
            await client.DeleteAsync($"api/Satis/Delete/{id}");
            return RedirectToAction("Index");
        }
    }
}
