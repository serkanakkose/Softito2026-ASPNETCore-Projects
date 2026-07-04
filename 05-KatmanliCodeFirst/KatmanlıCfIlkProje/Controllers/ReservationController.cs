using KatmanlıCfIlkProje.DataAccess;
using KatmanlıCfIlkProje.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KatmanlıCfIlkProje.Controllers
{
    public class ReservationController : Controller
    {
        private readonly AppDbContext dbcontext;

        public ReservationController(AppDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public IActionResult Index()
        {
            var list = dbcontext.Reservation
                .Include(r => r.Customer)
                .Include(r => r.Room)
                .ToList();

            return View(list);
        }

        public IActionResult Create()
        {
            ViewBag.Customers = new SelectList(dbcontext.Customers.ToList(), "CustomerId", "FirstName");
            ViewBag.Rooms = new SelectList(dbcontext.Rooms.ToList(), "RoomId", "RoomNumber");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Reservation reservation)
        {
            var room = dbcontext.Rooms.Find(reservation.RoomId);
            if (room != null)
            {
                var gun = (reservation.CheckOutDate - reservation.CheckInDate).Days;
                if (gun < 1) gun = 1;
                reservation.TotalPrice = gun * room.PricePerNight;
            }

            dbcontext.Reservation.Add(reservation);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var result = dbcontext.Reservation.Find(id);

            if (result == null)
                return NotFound();

            ViewBag.Customers = new SelectList(dbcontext.Customers.ToList(), "CustomerId", "FirstName", result.CustomerId);
            ViewBag.Rooms = new SelectList(dbcontext.Rooms.ToList(), "RoomId", "RoomNumber", result.RoomId);
            return View(result);
        }

        [HttpPost]
        public IActionResult Edit(Reservation reservation)
        {
            var room = dbcontext.Rooms.Find(reservation.RoomId);
            if (room != null)
            {
                var gun = (reservation.CheckOutDate - reservation.CheckInDate).Days;
                if (gun < 1) gun = 1;
                reservation.TotalPrice = gun * room.PricePerNight;
            }

            dbcontext.Reservation.Update(reservation);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var result = dbcontext.Reservation
                .Include(r => r.Customer)
                .Include(r => r.Room)
                .FirstOrDefault(r => r.ReservationId == id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        [HttpPost]
        public IActionResult Delete(Reservation reservation)
        {
            dbcontext.Reservation.Remove(reservation);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
