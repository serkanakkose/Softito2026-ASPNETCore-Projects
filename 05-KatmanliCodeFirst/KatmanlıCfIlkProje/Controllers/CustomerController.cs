using KatmanlıCfIlkProje.DataAccess;
using KatmanlıCfIlkProje.Model;
using Microsoft.AspNetCore.Mvc;

namespace KatmanlıCfIlkProje.Controllers
{
    public class CustomerController : Controller
    {
        private readonly AppDbContext dbcontext;

        public CustomerController(AppDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public IActionResult Index(string searchString)
        {
            var query = dbcontext.Customers.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x =>
                    x.FirstName.Contains(searchString) ||
                    x.LastName.Contains(searchString) ||
                    x.Email.Contains(searchString));

                ViewBag.CurrentFilter = searchString;
            }

            return View(query.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            dbcontext.Customers.Add(customer);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var result = dbcontext.Customers.Find(id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        [HttpPost]
        public IActionResult Edit(Customer customer)
        {
            dbcontext.Customers.Update(customer);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var result = dbcontext.Customers.Find(id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        [HttpPost]
        public IActionResult Delete(Customer customer)
        {
            dbcontext.Customers.Remove(customer);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
