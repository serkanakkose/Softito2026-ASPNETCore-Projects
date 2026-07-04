using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectCodeFirst.Models;

namespace ProjectCodeFirst.Controllers;

public class SaleController : Controller
{
    private readonly ArtGalleryDbContext dbcontext;

    public SaleController(ArtGalleryDbContext dbcontext)
    {
        this.dbcontext = dbcontext;
    }

    public IActionResult Index(string searchString)
    {
        var query = dbcontext.Sales
            .Include(s => s.Artwork).ThenInclude(a => a.Artist)
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(x => x.BuyerName.Contains(searchString));
            ViewBag.CurrentFilter = searchString;
        }

        return View(query.OrderByDescending(x => x.SaleDate).ToList());
    }

    public IActionResult Create()
    {
        ViewBag.Artworks = dbcontext.Artworks.Include(a => a.Artist).ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Create(Sale sale)
    {
        dbcontext.Sales.Add(sale);
        dbcontext.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        ViewBag.Artworks = dbcontext.Artworks.Include(a => a.Artist).ToList();
        var result = dbcontext.Sales.Find(id);
        if (result == null) return NotFound();
        return View(result);
    }

    [HttpPost]
    public IActionResult Edit(Sale sale)
    {
        dbcontext.Sales.Update(sale);
        dbcontext.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var result = dbcontext.Sales
            .Include(s => s.Artwork).ThenInclude(a => a.Artist)
            .FirstOrDefault(x => x.SaleId == id);
        if (result == null) return NotFound();
        return View(result);
    }

    [HttpPost]
    public IActionResult Delete(Sale sale)
    {
        dbcontext.Sales.Remove(sale);
        dbcontext.SaveChanges();
        return RedirectToAction("Index");
    }
}
