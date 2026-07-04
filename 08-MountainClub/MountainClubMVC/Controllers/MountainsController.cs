using Microsoft.AspNetCore.Mvc;
using MountainClubMVC.Models;
using Newtonsoft.Json;

namespace MountainClubMVC.Controllers
{
    public class MountainsController : Controller
    {
        public IActionResult Index()
        {
            HttpClient client = new HttpClient();

            var response = client.GetAsync(
                "https://localhost:7293/api/Mountains/GetMountains").Result;

            List<Mountains> mountains = JsonConvert.DeserializeObject<List<Mountains>>
                (response.Content.ReadAsStringAsync().Result);

            return View(mountains);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Mountains());
        }

        [HttpPost]
        public IActionResult Create(Mountains mountain)
        {
            HttpClient client = new HttpClient();

            StringContent content = new StringContent(
                JsonConvert.SerializeObject(mountain),
                System.Text.Encoding.UTF8,
                "application/json");

            var response = client.PostAsync(
                "https://localhost:7293/api/Mountains/AddMountains",
                content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            HttpClient client = new HttpClient();

            var response = client.GetAsync(
                $"https://localhost:7293/api/Mountains/GetMountainsById/{id}").Result;

            var mountain = JsonConvert.DeserializeObject<Mountains>
                (response.Content.ReadAsStringAsync().Result);

            return View(mountain);
        }

        [HttpPost]
        public IActionResult Edit(Mountains mountain)
        {
            HttpClient client = new HttpClient();

            StringContent content = new StringContent(
                JsonConvert.SerializeObject(mountain),
                System.Text.Encoding.UTF8,
                "application/json");

            var response = client.PutAsync(
                $"https://localhost:7293/api/Mountains/UpdateMountains/{mountain.MountainId}",
                content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            HttpClient client = new HttpClient();

            var response = client.DeleteAsync(
                $"https://localhost:7293/api/Mountains/DeleteMountains/{id}").Result;

            return RedirectToAction("Index");
        }
    }
}