using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjectInterfaceORM.Data.Abstract;
using ProjectInterfaceORM.Data.Context;
using ProjectInterfaceORM.Models.User;
using ProjectInterfaceORM.ViewModels;

namespace ProjectInterfaceORM.Areas.User.Controllers
{
    [Area("User")]
    [Authorize]
    public class ReservationController : Controller
    {
        private readonly IUnitOfWork _uow;
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<ReservationController> _logger;

        public ReservationController(
            IUnitOfWork uow,
            AppDbContext context,
            UserManager<AppUser> userManager,
            ILogger<ReservationController> logger)
        {
            _uow = uow;
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            if (user == null) return Challenge();

            var list = await _context.Reservations
                .Include(r => r.WorkspaceRoom)
                    .ThenInclude(w => w.Branch)
                .Where(r => r.AppUserId == user.Id)
                .OrderByDescending(r => r.ReservationDate)
                .ToListAsync();
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? roomId)
        {
            var vm = new ReservationViewModel
            {
                Reservation = new Reservation
                {
                    ReservationDate = DateTime.Today,
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(10, 0, 0),
                    WorkspaceRoomId = roomId ?? 0
                }
            };
            vm = await PopulateRoomsAsync(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReservationViewModel vm)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            if (user == null) return Challenge();

            if (!ModelState.IsValid)
                return View(await PopulateRoomsAsync(vm));

            var room = await _context.WorkspaceRooms.FindAsync(vm.Reservation.WorkspaceRoomId);
            if (room == null)
            {
                ModelState.AddModelError("", "Oda bulunamadı");
                return View(await PopulateRoomsAsync(vm));
            }

            if (vm.Reservation.EndTime <= vm.Reservation.StartTime)
            {
                ModelState.AddModelError("", "Bitiş saati başlangıç saatinden büyük olmalı");
                return View(await PopulateRoomsAsync(vm));
            }

            var hours = (decimal)(vm.Reservation.EndTime - vm.Reservation.StartTime).TotalHours;
            vm.Reservation.TotalPrice = hours * room.PricePerHour;
            vm.Reservation.AppUserId = user.Id;
            vm.Reservation.IsApproved = false;

            await _uow.Reservations.AddAsync(vm.Reservation);
            await _uow.CommitAsync();

            _logger.LogInformation("Rezervasyon oluşturuldu: User={UserId}, Room={RoomId}, Toplam={Total}",
                user.Id, vm.Reservation.WorkspaceRoomId, vm.Reservation.TotalPrice);
            TempData["Success"] = "Rezervasyon oluşturuldu, admin onayı bekleniyor";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null || reservation.AppUserId != user!.Id) return NotFound();

            _context.Reservations.Remove(reservation);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Rezervasyon iptal edildi";
            return RedirectToAction(nameof(Index));
        }

        private async Task<ReservationViewModel> PopulateRoomsAsync(ReservationViewModel vm)
        {
            var rooms = await _context.WorkspaceRooms
                .Include(r => r.Branch)
                .AsNoTracking()
                .ToListAsync();

            vm.Rooms = rooms.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = $"{r.RoomName} — {r.Branch.Name} ({r.PricePerHour:C}/saat)",
                Selected = r.Id == vm.Reservation.WorkspaceRoomId
            });
            return vm;
        }
    }
}
