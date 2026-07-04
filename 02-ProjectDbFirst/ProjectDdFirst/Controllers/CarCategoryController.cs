using Microsoft.AspNetCore.Mvc;
using ProjectDdFirst.Models;

namespace ProjectDdFirst.Controllers
{
    public class CarCategoryController : Controller
    {
        private readonly CarRentalDbContext dbcontext;

        public CarCategoryController(CarRentalDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        // Listeleme + Arama
        public IActionResult Index(string searchString)
        {
            var query = dbcontext.CarCategories.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.CategoryName.Contains(searchString));

                ViewBag.CurrentFilter = searchString;
            }

            return View(query.ToList());
        }

        // Form Aç
        public IActionResult Create()
        {
            return View();
        }

        // Kaydet
        [HttpPost]
        public IActionResult Create(CarCategory category)
        {
            dbcontext.CarCategories.Add(category);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        // Güncelleme Formu
        public IActionResult Edit(int id)
        {
            var result = dbcontext.CarCategories.Find(id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        // Güncelle
        [HttpPost]
        public IActionResult Edit(CarCategory category)
        {
            dbcontext.CarCategories.Update(category);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        // Silme Sayfası
        public IActionResult Delete(int id)
        {
            var result = dbcontext.CarCategories.Find(id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        // Sil
        [HttpPost]
        public IActionResult Delete(CarCategory category)
        {
            dbcontext.CarCategories.Remove(category);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}