using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectCodeFirst.Models;

namespace ProjectCodeFirst.Controllers;

public class ExhibitionController : Controller
{
    private readonly ArtGalleryDbContext dbcontext;

    public ExhibitionController(ArtGalleryDbContext dbcontext)
    {
        this.dbcontext = dbcontext;
    }

    public IActionResult Index(string searchString)
    {
        var query = dbcontext.Exhibitions.Include(e => e.Artist).AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(x => x.Title.Contains(searchString) || x.VenueName.Contains(searchString));
            ViewBag.CurrentFilter = searchString;
        }

        return View(query.OrderByDescending(x => x.StartDate).ToList());
    }

    public IActionResult Create()
    {
        ViewBag.Artists = dbcontext.Artists.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Create(Exhibition exhibition)
    {
        dbcontext.Exhibitions.Add(exhibition);
        dbcontext.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        ViewBag.Artists = dbcontext.Artists.ToList();
        var result = dbcontext.Exhibitions.Find(id);
        if (result == null) return NotFound();
        return View(result);
    }

    [HttpPost]
    public IActionResult Edit(Exhibition exhibition)
    {
        dbcontext.Exhibitions.Update(exhibition);
        dbcontext.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var result = dbcontext.Exhibitions
            .Include(e => e.Artist)
            .FirstOrDefault(x => x.ExhibitionId == id);
        if (result == null) return NotFound();
        return View(result);
    }

    [HttpPost]
    public IActionResult Delete(Exhibition exhibition)
    {
        dbcontext.Exhibitions.Remove(exhibition);
        dbcontext.SaveChanges();
        return RedirectToAction("Index");
    }
}
