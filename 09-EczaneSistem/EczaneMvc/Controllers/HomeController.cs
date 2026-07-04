using System.Diagnostics;
using EczaneMvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EczaneMvc.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _http;
        public HomeController(IHttpClientFactory http) { _http = http; }

        public async Task<IActionResult> Index()
        {
            using var client = _http.CreateClient("EczaneApi");

            var ilaclar = await Fetch<List<Ilac>>(client, "api/Ilac/GetAll") ?? new();
            var kategoriler = await Fetch<List<Kategori>>(client, "api/Kategori/GetAll") ?? new();
            var ureticiler = await Fetch<List<Uretici>>(client, "api/Uretici/GetAll") ?? new();
            var musteriler = await Fetch<List<Musteri>>(client, "api/Musteri/GetAll") ?? new();
            var satislar = await Fetch<List<Satis>>(client, "api/Satis/GetAll") ?? new();

            ViewBag.IlacCount = ilaclar.Count;
            ViewBag.KategoriCount = kategoriler.Count;
            ViewBag.UreticiCount = ureticiler.Count;
            ViewBag.MusteriCount = musteriler.Count;
            ViewBag.SatisCount = satislar.Count;
            ViewBag.ToplamGelir = satislar.Sum(s => s.ToplamTutar);
            ViewBag.DusukStok = ilaclar.Where(i => i.StokAdedi < 100).OrderBy(i => i.StokAdedi).Take(5).ToList();
            ViewBag.SonSatislar = satislar.OrderByDescending(s => s.SatisTarihi).Take(5).ToList();

            return View();
        }

        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

        private static async Task<T?> Fetch<T>(HttpClient client, string path)
        {
            try
            {
                var response = await client.GetAsync(path);
                if (!response.IsSuccessStatusCode) return default;
                var body = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(body);
            }
            catch { return default; }
        }
    }
}
