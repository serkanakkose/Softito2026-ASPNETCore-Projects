using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectInterfaceORM.Data.Abstract;
using ProjectInterfaceORM.Models.Admin;

namespace ProjectInterfaceORM.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AmenityController : Controller
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<AmenityController> _logger;

        public AmenityController(IUnitOfWork uow, ILogger<AmenityController> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        public async Task<IActionResult> Index() => View(await _uow.Amenities.GetAllAsync());

        [HttpGet]
        public IActionResult Create() => View(new Amenity());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Amenity model)
        {
            if (!ModelState.IsValid) return View(model);
            await _uow.Amenities.AddAsync(model);
            await _uow.CommitAsync();
            _logger.LogInformation("Amenity eklendi: {Name}", model.Name);
            TempData["Success"] = "Özellik eklendi";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var amenity = await _uow.Amenities.GetByIdAsync(id);
            if (amenity == null) return NotFound();
            return View(amenity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Amenity model)
        {
            if (!ModelState.IsValid) return View(model);
            _uow.Amenities.Update(model);
            await _uow.CommitAsync();
            TempData["Success"] = "Özellik güncellendi";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var amenity = await _uow.Amenities.GetByIdAsync(id);
            if (amenity == null) return NotFound();
            _uow.Amenities.Delete(amenity);
            await _uow.CommitAsync();
            TempData["Success"] = "Özellik silindi";
            return RedirectToAction(nameof(Index));
        }
    }
}
