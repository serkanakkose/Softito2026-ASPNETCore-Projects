using Microsoft.AspNetCore.Mvc;
using ProjectDdFirst.Models;

namespace ProjectDdFirst.Controllers
{
    public class CustomerController : Controller
    {
        private readonly CarRentalDbContext dbcontext;

        public CustomerController(CarRentalDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        // LIST + SEARCH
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

        // CREATE FORM
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            dbcontext.Customers.Add(customer);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        // EDIT FORM
        public IActionResult Edit(int id)
        {
            var result = dbcontext.Customers.Find(id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Customer customer)
        {
            dbcontext.Customers.Update(customer);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        // DELETE CONFIRM
        public IActionResult Delete(int id)
        {
            var result = dbcontext.Customers.Find(id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        // DELETE POST
        [HttpPost]
        public IActionResult Delete(Customer customer)
        {
            dbcontext.Customers.Remove(customer);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}