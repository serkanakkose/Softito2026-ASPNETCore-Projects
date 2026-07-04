using Microsoft.AspNetCore.Mvc;
using MountainClubMVC.Models;
using Newtonsoft.Json;
using System.Diagnostics;

namespace MountainClubMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            try
            {
                using HttpClient client = new HttpClient();

                var climbersJson    = client.GetAsync("https://localhost:7293/api/Climbers/GetClimbers").Result.Content.ReadAsStringAsync().Result;
                var mountainsJson   = client.GetAsync("https://localhost:7293/api/Mountains/GetMountains").Result.Content.ReadAsStringAsync().Result;
                var equipmentsJson  = client.GetAsync("https://localhost:7293/api/Equipments/GetEquipments").Result.Content.ReadAsStringAsync().Result;
                var expeditionsJson = client.GetAsync("https://localhost:7293/api/Expeditions/GetExpeditions").Result.Content.ReadAsStringAsync().Result;

                var climbers    = JsonConvert.DeserializeObject<List<Climbers>>(climbersJson)    ?? new List<Climbers>();
                var mountains   = JsonConvert.DeserializeObject<List<Mountains>>(mountainsJson)   ?? new List<Mountains>();
                var equipments  = JsonConvert.DeserializeObject<List<Equipments>>(equipmentsJson) ?? new List<Equipments>();
                var expeditions = JsonConvert.DeserializeObject<List<Expeditions>>(expeditionsJson) ?? new List<Expeditions>();

                ViewBag.ClimberCount    = climbers.Count;
                ViewBag.MountainCount   = mountains.Count;
                ViewBag.EquipmentCount  = equipments.Count;
                ViewBag.ExpeditionCount = expeditions.Count;

                ViewBag.TopMountains = mountains.OrderByDescending(m => m.Height).Take(3).ToList();
                ViewBag.RecentExpeditions = expeditions.OrderBy(e => e.ExpeditionDate).Take(3).ToList();
            }
            catch
            {
                ViewBag.ClimberCount = 0;
                ViewBag.MountainCount = 0;
                ViewBag.EquipmentCount = 0;
                ViewBag.ExpeditionCount = 0;
                ViewBag.TopMountains = new List<Mountains>();
                ViewBag.RecentExpeditions = new List<Expeditions>();
                ViewBag.ApiError = true;
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
