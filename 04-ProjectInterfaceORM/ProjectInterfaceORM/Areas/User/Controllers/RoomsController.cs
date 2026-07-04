using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ProjectInterfaceORM.Data.Context;

namespace ProjectInterfaceORM.Areas.User.Controllers
{
    [Area("User")]
    [Authorize]
    public class RoomsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;

        public RoomsController(AppDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<IActionResult> Index(int? branchId)
        {
            ViewBag.Branches = await _context.Branches.AsNoTracking().ToListAsync();
            ViewBag.SelectedBranch = branchId;

            var query = _context.WorkspaceRooms
                .Include(r => r.Branch)
                .Include(r => r.RoomAmenities)
                    .ThenInclude(ra => ra.Amenity)
                .AsQueryable();

            if (branchId.HasValue)
                query = query.Where(r => r.BranchId == branchId.Value);

            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var room = await _context.WorkspaceRooms
                .Include(r => r.Branch)
                .Include(r => r.RoomAmenities)
                    .ThenInclude(ra => ra.Amenity)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (room == null) return NotFound();
            return View(room);
        }
    }
}
