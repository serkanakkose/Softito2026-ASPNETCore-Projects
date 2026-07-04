using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectDdFirst.Models;
using System.Diagnostics;

namespace ProjectDdFirst.Controllers
{
    public class HomeController : Controller
    {
        private readonly CarRentalDbContext _context;

        public HomeController(CarRentalDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.CarCount      = _context.Cars.Count();
            ViewBag.BrandCount    = _context.Brands.Count();
            ViewBag.CustomerCount = _context.Customers.Count();
            ViewBag.RentalCount   = _context.Rentals.Count();

            ViewBag.MostExpensiveCars = _context.Cars
                .Include(c => c.Brand)
                .OrderByDescending(c => c.DailyPrice)
                .Take(3)
                .ToList();

            ViewBag.LatestRentals = _context.Rentals
                .Include(r => r.Customer)
                .Include(r => r.Car)
                .ThenInclude(c => c.Brand)
                .OrderByDescending(r => r.RentalId)
                .Take(4)
                .ToList();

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

        public IActionResult Test()
        {
            return Content($"Araç Sayısı: {_context.Cars.Count()}");
        }
    }
}
