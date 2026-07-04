using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectDdFirst.Models;

namespace ProjectDdFirst.Controllers
{
    public class ReportsController : Controller
    {
        private readonly CarRentalDbContext dbcontext;

        public ReportsController(CarRentalDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        // Ana rapor ekranı
        public IActionResult Index()
        {
            ViewBag.Brands = dbcontext.Brands.ToList();
            return View();
        }

        // 1-En Pahalı Araçlar
        public IActionResult MostExpensiveCars()
        {
            var values = dbcontext.Cars
                .Include(x => x.Brand)
                .OrderByDescending(x => x.DailyPrice)
                .Take(10)
                .ToList();

            return View(values);
        }

        // 2-En Çok Kiralanan Araçlar
        public IActionResult MostRentedCars()
        {
            var values = dbcontext.Rentals
                .GroupBy(x => new
                {
                    x.Car.Brand.BrandName,
                    x.Car.Model
                })
                .Select(x => new
                {
                    BrandName = x.Key.BrandName,
                    Model = x.Key.Model,
                    RentalCount = x.Count()
                })
                .OrderByDescending(x => x.RentalCount)
                .ToList();

            ViewBag.Values = values;

            return View();
        }

        // 3-Marka Bazlı Araç Sayıları
        public IActionResult CarsByBrand()
        {
            var values = dbcontext.Brands
                .Select(x => new
                {
                    BrandName = x.BrandName,
                    CarCount = x.Cars.Count()
                })
                .OrderByDescending(x => x.CarCount)
                .ToList();

            ViewBag.Values = values;

            return View();
        }

        // 4-Tarih Aralığına Göre Kiralamalar
        public IActionResult RentalsByDate(DateOnly? startDate, DateOnly? endDate)
        {
            var query = dbcontext.Rentals
                .Include(x => x.Car)
                .Include(x => x.Customer)
                .AsQueryable();

            if (startDate.HasValue && endDate.HasValue)
            {
                query = query.Where(x =>
                    x.StartDate >= startDate &&
                    x.EndDate <= endDate);
            }

            return View(query.ToList());
        }

        // 5-Markaya Göre Araçlar
        public IActionResult CarsBySelectedBrand(int? brandId)
        {
            ViewBag.Brands = dbcontext.Brands.ToList();

            var query = dbcontext.Cars
                .Include(x => x.Brand)
                .Include(x => x.Category)
                .AsQueryable();

            if (brandId.HasValue)
            {
                query = query.Where(x => x.BrandId == brandId);
            }

            return View(query.ToList());
        }

        // 6-Fiyat Aralığına Göre Araçlar
        public IActionResult CarsByPrice(decimal? minPrice, decimal? maxPrice)
        {
            var query = dbcontext.Cars
                .Include(x => x.Brand)
                .Include(x => x.Category)
                .AsQueryable();

            if (minPrice.HasValue)
                query = query.Where(x => x.DailyPrice >= minPrice);

            if (maxPrice.HasValue)
                query = query.Where(x => x.DailyPrice <= maxPrice);

            var values = query.Select(x => new
            {
                BrandName = x.Brand.BrandName,
                Model = x.Model,
                DailyPrice = x.DailyPrice
            }).ToList();

            ViewBag.Values = values;

            return View();
        }
    }
}