using Microsoft.AspNetCore.Mvc;
using MountainClubMVC.Models;
using Newtonsoft.Json;

namespace MountainClubMVC.Controllers
{
    public class EquipmentsController : Controller
    {
        public IActionResult Index()
        {
            HttpClient client = new HttpClient();
            var response = client.GetAsync("https://localhost:7293/api/Equipments/GetEquipments").Result;
            List<Equipments> equipments = JsonConvert.DeserializeObject<List<Equipments>>
                (response.Content.ReadAsStringAsync().Result);

            return View(equipments);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Equipments());
        }

        [HttpPost]
        public IActionResult Create(Equipments equipment)
        {
            HttpClient client = new HttpClient();

            StringContent content = new StringContent(
                JsonConvert.SerializeObject(equipment),
                System.Text.Encoding.UTF8,
                "application/json");

            var response = client.PostAsync(
                "https://localhost:7293/api/Equipments/AddEquipments",
                content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            HttpClient client = new HttpClient();

            var response = client.GetAsync(
                $"https://localhost:7293/api/Equipments/GetEquipmentsById/{id}").Result;

            var equipment = JsonConvert.DeserializeObject<Equipments>
                (response.Content.ReadAsStringAsync().Result);

            return View(equipment);
        }

        [HttpPost]
        public IActionResult Edit(Equipments equipment)
        {
            HttpClient client = new HttpClient();

            StringContent content = new StringContent(
                JsonConvert.SerializeObject(equipment),
                System.Text.Encoding.UTF8,
                "application/json");

            var response = client.PutAsync(
                $"https://localhost:7293/api/Equipments/UpdateEquipments/{equipment.EquipmentId}",
                content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            HttpClient client = new HttpClient();

            var response = client.DeleteAsync(
                $"https://localhost:7293/api/Equipments/DeleteEquipments/{id}").Result;

            return RedirectToAction("Index");
        }
    }
}