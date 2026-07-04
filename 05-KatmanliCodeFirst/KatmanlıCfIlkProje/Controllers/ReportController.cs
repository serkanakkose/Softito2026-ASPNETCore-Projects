using KatmanlıCfIlkProje.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KatmanlıCfIlkProje.Controllers
{
    public class ReportController : Controller
    {
        private readonly AppDbContext dbcontext;

        public ReportController(AppDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ActiveReservations()
        {
            var bugun = DateTime.Now;

            var list = dbcontext.Reservation
                .Include(r => r.Customer)
                .Include(r => r.Room)
                .Where(r => !r.IsCancelled && r.CheckOutDate >= bugun)
                .OrderBy(r => r.CheckInDate)
                .ToList();

            return View(list);
        }

        public IActionResult AvailableRooms()
        {
            var list = dbcontext.Rooms
                .Where(r => r.IsAvailable)
                .OrderBy(r => r.RoomNumber)
                .ToList();

            return View(list);
        }

        public IActionResult ReservationDetails()
        {
            var list = dbcontext.Reservation
                .Include(r => r.Customer)
                .Include(r => r.Room)
                .OrderByDescending(r => r.CheckInDate)
                .ToList();

            return View(list);
        }

        public IActionResult ReservationsByRoomType()
        {
            var data = dbcontext.Reservation
                .Include(r => r.Room)
                .GroupBy(r => r.Room.RoomType)
                .Select(g => new
                {
                    RoomType = g.Key,
                    RezervasyonSayisi = g.Count(),
                    ToplamCiro = g.Sum(r => r.TotalPrice)
                })
                .OrderByDescending(x => x.RezervasyonSayisi)
                .ToList();

            return View(data);
        }

        public IActionResult SuiteReservations()
        {
            var list = dbcontext.Reservation
                .Include(r => r.Customer)
                .Include(r => r.Room)
                .Where(r => r.Room.RoomType == "Suite")
                .OrderBy(r => r.CheckInDate)
                .ToList();

            return View(list);
        }
    }
}
