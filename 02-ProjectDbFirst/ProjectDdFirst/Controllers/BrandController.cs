using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectDdFirst.Models;

namespace ProjectDdFirst.Controllers
{
    public class BrandController : Controller
    {
        private readonly CarRentalDbContext dbcontext;

        public BrandController(CarRentalDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        // Listeleme + Arama
        public IActionResult Index(string searchString)
        {
            var query = dbcontext.Brands.Include(b => b.Cars).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.BrandName.Contains(searchString));
                ViewBag.CurrentFilter = searchString;
            }

            return View(query.ToList());
        }

        // Ekleme Formu
        public IActionResult Create()
        {
            return View();
        }

        // Ekleme İşlemi
        [HttpPost]
        public IActionResult Create(Brand brand)
        {
            dbcontext.Brands.Add(brand);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        // Düzenleme Formu
        public IActionResult Edit(int id)
        {
            var result = dbcontext.Brands.Find(id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        // Güncelleme
        [HttpPost]
        public IActionResult Edit(Brand brand)
        {
            dbcontext.Brands.Update(brand);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        // Silme Onay Sayfası
        public IActionResult Delete(int id)
        {
            var result = dbcontext.Brands.Find(id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        // Silme İşlemi
        [HttpPost]
        public IActionResult Delete(Brand brand)
        {
            dbcontext.Brands.Remove(brand);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}