using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectInterfaceORM.Data.Context;
using ProjectInterfaceORM.Models.User;

namespace ProjectInterfaceORM.Areas.User.Controllers
{
    [Area("User")]
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public HomeController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            ViewBag.FullName = user?.FullName;
            ViewBag.Balance = user?.WalletBalance ?? 0;
            ViewBag.MyReservationCount = user == null ? 0 :
                await _context.Reservations.CountAsync(r => r.AppUserId == user.Id);
            ViewBag.RoomCount = await _context.WorkspaceRooms.CountAsync();
            return View();
        }
    }
}
