using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectInterfaceORM.Data.Context;

namespace ProjectInterfaceORM.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            ViewBag.BranchCount = await _context.Branches.CountAsync();
            ViewBag.RoomCount = await _context.WorkspaceRooms.CountAsync();
            ViewBag.AmenityCount = await _context.Amenities.CountAsync();
            ViewBag.UserCount = await _context.Users.CountAsync();
            ViewBag.ReservationCount = await _context.Reservations.CountAsync();
            ViewBag.PendingReservations = await _context.Reservations.CountAsync(r => !r.IsApproved);
            return View();
        }
    }
}
