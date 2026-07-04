using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectDdFirst.Models;

namespace ProjectDdFirst.Controllers
{
    public class CarController : Controller
    {
        private readonly CarRentalDbContext dbcontext;

        public CarController(CarRentalDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        // LIST + SEARCH
        public IActionResult Index(string searchString)
        {
            var query = dbcontext.Cars
                .Include(x => x.Brand)
                .Include(x => x.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.Model.Contains(searchString));

                ViewBag.CurrentFilter = searchString;
            }

            return View(query.ToList());
        }

        // CREATE FORM
        public IActionResult Create()
        {
            ViewBag.Brands = dbcontext.Brands.ToList();
            ViewBag.Categories = dbcontext.CarCategories.ToList();

            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Car car)
        {
            dbcontext.Cars.Add(car);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        // EDIT FORM
        public IActionResult Edit(int id)
        {
            ViewBag.Brands = dbcontext.Brands.ToList();
            ViewBag.Categories = dbcontext.CarCategories.ToList();

            var result = dbcontext.Cars.Find(id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Car car)
        {
            dbcontext.Cars.Update(car);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var result = dbcontext.Cars
                .Include(x => x.Brand)
                .Include(x => x.Category)
                .FirstOrDefault(x => x.CarId == id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        [HttpPost]
        public IActionResult Delete(Car car)
        {
            dbcontext.Cars.Remove(car);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}