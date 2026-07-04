using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectCodeFirst.Models;

namespace ProjectCodeFirst.Controllers;

public class CategoryController : Controller
{
    private readonly ArtGalleryDbContext dbcontext;

    public CategoryController(ArtGalleryDbContext dbcontext)
    {
        this.dbcontext = dbcontext;
    }

    public IActionResult Index(string searchString)
    {
        var query = dbcontext.Categories.Include(c => c.Artworks).AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(x => x.Name.Contains(searchString));
            ViewBag.CurrentFilter = searchString;
        }

        return View(query.ToList());
    }

    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(Category category)
    {
        dbcontext.Categories.Add(category);
        dbcontext.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        var result = dbcontext.Categories.Find(id);
        if (result == null) return NotFound();
        return View(result);
    }

    [HttpPost]
    public IActionResult Edit(Category category)
    {
        dbcontext.Categories.Update(category);
        dbcontext.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var result = dbcontext.Categories
            .Include(c => c.Artworks)
            .FirstOrDefault(x => x.CategoryId == id);
        if (result == null) return NotFound();
        return View(result);
    }

    [HttpPost]
    public IActionResult Delete(Category category)
    {
        dbcontext.Categories.Remove(category);
        dbcontext.SaveChanges();
        return RedirectToAction("Index");
    }
}
