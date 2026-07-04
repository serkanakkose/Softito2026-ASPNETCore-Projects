using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectCodeFirst.Models;

namespace ProjectCodeFirst.Controllers;

public class ArtistController : Controller
{
    private readonly ArtGalleryDbContext dbcontext;

    public ArtistController(ArtGalleryDbContext dbcontext)
    {
        this.dbcontext = dbcontext;
    }

    public IActionResult Index(string searchString)
    {
        var query = dbcontext.Artists.Include(a => a.Artworks).AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(x => x.FullName.Contains(searchString));
            ViewBag.CurrentFilter = searchString;
        }

        return View(query.ToList());
    }

    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(Artist artist)
    {
        dbcontext.Artists.Add(artist);
        dbcontext.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        var result = dbcontext.Artists.Find(id);
        if (result == null) return NotFound();
        return View(result);
    }

    [HttpPost]
    public IActionResult Edit(Artist artist)
    {
        dbcontext.Artists.Update(artist);
        dbcontext.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var result = dbcontext.Artists
            .Include(a => a.Artworks)
            .FirstOrDefault(x => x.ArtistId == id);
        if (result == null) return NotFound();
        return View(result);
    }

    [HttpPost]
    public IActionResult Delete(Artist artist)
    {
        dbcontext.Artists.Remove(artist);
        dbcontext.SaveChanges();
        return RedirectToAction("Index");
    }
}
