using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjectInterfaceORM.Data.Abstract;
using ProjectInterfaceORM.Data.Context;
using ProjectInterfaceORM.Models.Admin;
using ProjectInterfaceORM.Models.User;
using ProjectInterfaceORM.ViewModels;

namespace ProjectInterfaceORM.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class WorkspaceRoomController : Controller
    {
        private readonly IUnitOfWork _uow;
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<WorkspaceRoomController> _logger;

        public WorkspaceRoomController(
            IUnitOfWork uow,
            AppDbContext context,
            IWebHostEnvironment env,
            ILogger<WorkspaceRoomController> logger)
        {
            _uow = uow;
            _context = context;
            _env = env;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var rooms = await _context.WorkspaceRooms
                .Include(r => r.Branch)
                .Include(r => r.RoomAmenities)
                    .ThenInclude(ra => ra.Amenity)
                .ToListAsync();
            return View(rooms);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = await BuildViewModelAsync(new WorkspaceRoom());
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkspaceRoomViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                var rebuilt = await BuildViewModelAsync(vm.Room);
                rebuilt.SelectedAmenityIds = vm.SelectedAmenityIds;
                return View(rebuilt);
            }

            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
                vm.Room.ImageUrl = await SaveImageAsync(vm.ImageFile);
            else
                vm.Room.ImageUrl = "/img/rooms/default.svg";

            await _uow.WorkspaceRooms.AddAsync(vm.Room);
            await _uow.CommitAsync();

            if (vm.SelectedAmenityIds?.Any() == true)
            {
                foreach (var amenityId in vm.SelectedAmenityIds)
                    _context.RoomAmenities.Add(new RoomAmenity { WorkspaceRoomId = vm.Room.Id, AmenityId = amenityId });
                await _context.SaveChangesAsync();
            }

            _logger.LogInformation("Oda eklendi: {RoomName}", vm.Room.RoomName);
            TempData["Success"] = "Oda eklendi";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var room = await _context.WorkspaceRooms
                .Include(r => r.RoomAmenities)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (room == null) return NotFound();

            var vm = await BuildViewModelAsync(room);
            vm.SelectedAmenityIds = room.RoomAmenities.Select(ra => ra.AmenityId).ToList();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(WorkspaceRoomViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                var rebuilt = await BuildViewModelAsync(vm.Room);
                rebuilt.SelectedAmenityIds = vm.SelectedAmenityIds;
                return View(rebuilt);
            }

            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
                vm.Room.ImageUrl = await SaveImageAsync(vm.ImageFile);

            _uow.WorkspaceRooms.Update(vm.Room);
            await _uow.CommitAsync();

            var existing = _context.RoomAmenities.Where(ra => ra.WorkspaceRoomId == vm.Room.Id);
            _context.RoomAmenities.RemoveRange(existing);
            await _context.SaveChangesAsync();

            if (vm.SelectedAmenityIds?.Any() == true)
            {
                foreach (var amenityId in vm.SelectedAmenityIds)
                    _context.RoomAmenities.Add(new RoomAmenity { WorkspaceRoomId = vm.Room.Id, AmenityId = amenityId });
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Oda güncellendi";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var room = await _uow.WorkspaceRooms.GetByIdAsync(id);
            if (room == null) return NotFound();
            _uow.WorkspaceRooms.Delete(room);
            await _uow.CommitAsync();
            TempData["Success"] = "Oda silindi";
            return RedirectToAction(nameof(Index));
        }

        private async Task<WorkspaceRoomViewModel> BuildViewModelAsync(WorkspaceRoom room)
        {
            var branches = await _context.Branches.AsNoTracking().ToListAsync();
            var amenities = await _context.Amenities.AsNoTracking().ToListAsync();

            return new WorkspaceRoomViewModel
            {
                Room = room,
                Branches = branches.Select(b => new SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = $"{b.Name} ({b.City})",
                    Selected = b.Id == room.BranchId
                }),
                Amenities = amenities.Select(a => new SelectListItem
                {
                    Value = a.Id.ToString(),
                    Text = a.Name
                })
            };
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, "img", "rooms");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(folder, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/img/rooms/{fileName}";
        }
    }
}
