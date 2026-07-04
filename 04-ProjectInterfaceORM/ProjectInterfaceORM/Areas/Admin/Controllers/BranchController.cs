using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectInterfaceORM.Data.Abstract;
using ProjectInterfaceORM.Models.Admin;

namespace ProjectInterfaceORM.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BranchController : Controller
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<BranchController> _logger;

        public BranchController(IUnitOfWork uow, ILogger<BranchController> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _uow.Branches.GetAllAsync();
            return View(list);
        }

        [HttpGet]
        public IActionResult Create() => View(new Branch());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Branch model)
        {
            if (!ModelState.IsValid) return View(model);
            await _uow.Branches.AddAsync(model);
            await _uow.CommitAsync();
            _logger.LogInformation("Yeni şube eklendi: {Name}", model.Name);
            TempData["Success"] = "Şube eklendi";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var branch = await _uow.Branches.GetByIdAsync(id);
            if (branch == null) return NotFound();
            return View(branch);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Branch model)
        {
            if (!ModelState.IsValid) return View(model);
            _uow.Branches.Update(model);
            await _uow.CommitAsync();
            _logger.LogInformation("Şube güncellendi: {Id}", model.Id);
            TempData["Success"] = "Şube güncellendi";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var branch = await _uow.Branches.GetByIdAsync(id);
            if (branch == null) return NotFound();
            _uow.Branches.Delete(branch);
            await _uow.CommitAsync();
            _logger.LogWarning("Şube silindi: {Id}", id);
            TempData["Success"] = "Şube silindi";
            return RedirectToAction(nameof(Index));
        }
    }
}
