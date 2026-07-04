using Microsoft.AspNetCore.Mvc;
using JQueryCFproject.Models;

namespace JQueryCFproject.Controllers
{
    public class RecycleCenterController : Controller
    {
        private readonly AppDbContext _context;

        public RecycleCenterController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult CenterList()
        {
            var data = _context.RecycleCenters.ToList();
            return new JsonResult(data);
        }

        [HttpPost]
        public JsonResult AddCenter(RecycleCenter center)
        {
            var newCenter = new RecycleCenter()
            {
                CenterName = center.CenterName,
                Location = center.Location,
                DailyCapacityKg = center.DailyCapacityKg
            };

            _context.RecycleCenters.Add(newCenter);
            _context.SaveChanges();
            return new JsonResult("data Saved");
        }

        [HttpGet]
        public JsonResult Edit(int id)
        {
            var data = _context.RecycleCenters.Where(m => m.Id == id).SingleOrDefault();
            return new JsonResult(data);
        }

        [HttpPost]
        public JsonResult Update(RecycleCenter center)
        {
            _context.RecycleCenters.Update(center);
            _context.SaveChanges();
            return new JsonResult("Record updated");
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            var data = _context.RecycleCenters.Where(m => m.Id == id).SingleOrDefault();
            if (data != null)
            {
                _context.RecycleCenters.Remove(data);
                _context.SaveChanges();
                return new JsonResult("data deleted");
            }
            return new JsonResult("Record not found");
        }
    }
}