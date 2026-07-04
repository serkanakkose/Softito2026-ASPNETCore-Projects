using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectCodeFirst.Models;

namespace ProjectCodeFirst.Controllers;

public class ArtworkController : Controller
{
    private readonly ArtGalleryDbContext dbcontext;

    public ArtworkController(ArtGalleryDbContext dbcontext)
    {
        this.dbcontext = dbcontext;
    }

    public IActionResult Index(string searchString)
    {
        var query = dbcontext.Artworks
            .Include(a => a.Artist)
            .Include(a => a.Category)
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(x => x.Title.Contains(searchString));
            ViewBag.CurrentFilter = searchString;
        }

        return View(query.ToList());
    }

    public IActionResult Create()
    {
        ViewBag.Artists = dbcontext.Artists.ToList();
        ViewBag.Categories = dbcontext.Categories.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Create(Artwork artwork)
    {
        dbcontext.Artworks.Add(artwork);
        dbcontext.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        ViewBag.Artists = dbcontext.Artists.ToList();
        ViewBag.Categories = dbcontext.Categories.ToList();

        var result = dbcontext.Artworks.Find(id);
        if (result == null) return NotFound();
        return View(result);
    }

    [HttpPost]
    public IActionResult Edit(Artwork artwork)
    {
        dbcontext.Artworks.Update(artwork);
        dbcontext.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var result = dbcontext.Artworks
            .Include(a => a.Artist)
            .Include(a => a.Category)
            .FirstOrDefault(x => x.ArtworkId == id);
        if (result == null) return NotFound();
        return View(result);
    }

    [HttpPost]
    public IActionResult Delete(Artwork artwork)
    {
        dbcontext.Artworks.Remove(artwork);
        dbcontext.SaveChanges();
        return RedirectToAction("Index");
    }
}
