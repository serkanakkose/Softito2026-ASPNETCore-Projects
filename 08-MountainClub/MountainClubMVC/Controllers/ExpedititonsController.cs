using Microsoft.AspNetCore.Mvc;
using MountainClubMVC.Models;
using Newtonsoft.Json;

namespace MountainClubMVC.Controllers
{
    public class ExpeditionsController : Controller
    {
        public IActionResult Index()
        {
            HttpClient client = new HttpClient();

            var response = client.GetAsync(
                "https://localhost:7293/api/Expeditions/GetExpeditions").Result;

            List<Expeditions> expeditions = JsonConvert.DeserializeObject<List<Expeditions>>
                (response.Content.ReadAsStringAsync().Result);

            return View(expeditions);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Expeditions());
        }

        [HttpPost]
        public IActionResult Create(Expeditions expedition)
        {
            HttpClient client = new HttpClient();

            StringContent content = new StringContent(
                JsonConvert.SerializeObject(expedition),
                System.Text.Encoding.UTF8,
                "application/json");

            var response = client.PostAsync(
                "https://localhost:7293/api/Expeditions/AddExpeditions",
                content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            HttpClient client = new HttpClient();

            var response = client.GetAsync(
                $"https://localhost:7293/api/Expeditions/GetExpeditionsById/{id}").Result;

            var expedition = JsonConvert.DeserializeObject<Expeditions>
                (response.Content.ReadAsStringAsync().Result);

            return View(expedition);
        }

        [HttpPost]
        public IActionResult Edit(Expeditions expedition)
        {
            HttpClient client = new HttpClient();

            StringContent content = new StringContent(
                JsonConvert.SerializeObject(expedition),
                System.Text.Encoding.UTF8,
                "application/json");

            var response = client.PutAsync(
                $"https://localhost:7293/api/Expeditions/UpdateExpeditions/{expedition.ExpeditionId}",
                content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            HttpClient client = new HttpClient();

            var response = client.DeleteAsync(
                $"https://localhost:7293/api/Expeditions/DeleteExpeditions/{id}").Result;

            return RedirectToAction("Index");
        }
    }
}