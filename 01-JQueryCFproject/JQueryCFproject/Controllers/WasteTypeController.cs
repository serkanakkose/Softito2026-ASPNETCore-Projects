using Microsoft.AspNetCore.Mvc;
using JQueryCFproject.Models;

namespace JQueryCFproject.Controllers
{
    public class WasteTypeController : Controller
    {
        private readonly AppDbContext _context;

        public WasteTypeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult WasteTypeList()
        {
            var data = _context.WasteTypes.ToList();
            return new JsonResult(data);
        }

        [HttpPost]
        public JsonResult AddWasteType(WasteType wasteType)
        {
            var newType = new WasteType()
            {
                Name = wasteType.Name,
                PointPerKg = wasteType.PointPerKg
            };

            _context.WasteTypes.Add(newType);
            _context.SaveChanges();
            return new JsonResult("data Saved");
        }

        [HttpGet]
        public JsonResult Edit(int id)
        {
            var data = _context.WasteTypes.Where(m => m.Id == id).SingleOrDefault();
            return new JsonResult(data);
        }

        [HttpPost]
        public JsonResult Update(WasteType wasteType)
        {
            _context.WasteTypes.Update(wasteType);
            _context.SaveChanges();
            return new JsonResult("Record updated");
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            var data = _context.WasteTypes.Where(m => m.Id == id).SingleOrDefault();
            if (data != null)
            {
                _context.WasteTypes.Remove(data);
                _context.SaveChanges();
                return new JsonResult("data deleted");
            }
            return new JsonResult("Record not found");
        }
    }
}
