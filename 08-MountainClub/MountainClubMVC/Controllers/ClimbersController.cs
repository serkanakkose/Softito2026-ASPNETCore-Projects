using Microsoft.AspNetCore.Mvc;
using MountainClubMVC.Models;
using Newtonsoft.Json;

namespace MountainClubMVC.Controllers
{
    public class ClimbersController : Controller
    {
        public IActionResult Index()
        {
            HttpClient client = new HttpClient();

            var response = client.GetAsync(
                "https://localhost:7293/api/Climbers/GetClimbers").Result;

            List<Climbers> climbers = JsonConvert.DeserializeObject<List<Climbers>>(
                response.Content.ReadAsStringAsync().Result);

            return View(climbers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Climbers());
        }

        [HttpPost]
        public IActionResult Create(Climbers climbers)
        {
            HttpClient client = new HttpClient();

            StringContent content = new StringContent(
                JsonConvert.SerializeObject(climbers),
                System.Text.Encoding.UTF8,
                "application/json");

            var response = client.PostAsync(
                "https://localhost:7293/api/Climbers/AddClimbers",
                content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            HttpClient client = new HttpClient();

            var response = client.GetAsync(
                $"https://localhost:7293/api/Climbers/GetClimbersById/{id}").Result;

            var climbers = JsonConvert.DeserializeObject<Climbers>(
                response.Content.ReadAsStringAsync().Result);

            return View(climbers);
        }

        [HttpPost]
        public IActionResult Edit(Climbers climbers)
        {
            HttpClient client = new HttpClient();

            StringContent content = new StringContent(
                JsonConvert.SerializeObject(climbers),
                System.Text.Encoding.UTF8,
                "application/json");

            var response = client.PutAsync(
                $"https://localhost:7293/api/Climbers/UpdateClimbers/{climbers.ClimberId}",
                content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            HttpClient client = new HttpClient();

            var response = client.DeleteAsync(
                $"https://localhost:7293/api/Climbers/DeleteClimbers/{id}").Result;

            return RedirectToAction("Index");
        }
    }
}