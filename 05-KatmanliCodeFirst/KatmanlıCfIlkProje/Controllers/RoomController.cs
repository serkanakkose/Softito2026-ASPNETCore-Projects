using KatmanlıCfIlkProje.DataAccess;
using KatmanlıCfIlkProje.Model;
using Microsoft.AspNetCore.Mvc;

namespace KatmanlıCfIlkProje.Controllers
{
    public class RoomController : Controller
    {
        private readonly AppDbContext dbcontext;

        public RoomController(AppDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public IActionResult Index(string searchString)
        {
            var query = dbcontext.Rooms.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x =>
                    x.RoomNumber.Contains(searchString) ||
                    x.RoomType.Contains(searchString));

                ViewBag.CurrentFilter = searchString;
            }

            return View(query.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Room room)
        {
            dbcontext.Rooms.Add(room);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var result = dbcontext.Rooms.Find(id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        [HttpPost]
        public IActionResult Edit(Room room)
        {
            dbcontext.Rooms.Update(room);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var result = dbcontext.Rooms.Find(id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        [HttpPost]
        public IActionResult Delete(Room room)
        {
            dbcontext.Rooms.Remove(room);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
