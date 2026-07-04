using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectDdFirst.Models;

namespace ProjectDdFirst.Controllers
{
    public class RentalController : Controller
    {
        private readonly CarRentalDbContext dbcontext;

        public RentalController(CarRentalDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        // LIST
        public IActionResult Index()
        {
            var rentals = dbcontext.Rentals
                .Include(x => x.Customer)
                .Include(x => x.Car)
                    .ThenInclude(c => c.Brand)
                .ToList();

            return View(rentals);
        }

        // CREATE FORM
        public IActionResult Create()
        {
            ViewBag.Customers = dbcontext.Customers.ToList();
            ViewBag.Cars = dbcontext.Cars
                .Include(x => x.Brand)
                .ToList();

            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Rental rental)
        {
            var car = dbcontext.Cars.Find(rental.CarId);

            if (car != null)
            {
                int days = (rental.EndDate.DayNumber - rental.StartDate.DayNumber);
                if (days <= 0) days = 1;

                rental.TotalPrice = days * car.DailyPrice;
            }

            dbcontext.Rentals.Add(rental);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        // EDIT FORM
        public IActionResult Edit(int id)
        {
            ViewBag.Customers = dbcontext.Customers.ToList();
            ViewBag.Cars = dbcontext.Cars.ToList();

            var result = dbcontext.Rentals.Find(id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Rental rental)
        {
            var car = dbcontext.Cars.Find(rental.CarId);

            if (car != null)
            {
                int days = (rental.EndDate.DayNumber - rental.StartDate.DayNumber);
                if (days <= 0) days = 1;

                rental.TotalPrice = days * car.DailyPrice;
            }

            dbcontext.Rentals.Update(rental);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var result = dbcontext.Rentals
                .Include(x => x.Customer)
                .Include(x => x.Car)
                .FirstOrDefault(x => x.RentalId == id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        [HttpPost]
        public IActionResult Delete(Rental rental)
        {
            dbcontext.Rentals.Remove(rental);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}