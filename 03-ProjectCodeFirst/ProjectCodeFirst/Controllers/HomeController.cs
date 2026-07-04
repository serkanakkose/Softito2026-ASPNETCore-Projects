using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectCodeFirst.Models;
using System.Diagnostics;

namespace ProjectCodeFirst.Controllers;

public class HomeController : Controller
{
    private readonly ArtGalleryDbContext _context;

    public HomeController(ArtGalleryDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        ViewBag.ArtworkCount    = _context.Artworks.Count();
        ViewBag.ArtistCount     = _context.Artists.Count();
        ViewBag.CategoryCount   = _context.Categories.Count();
        ViewBag.ExhibitionCount = _context.Exhibitions.Count();
        ViewBag.SaleCount       = _context.Sales.Count();
        ViewBag.TotalRevenue    = _context.Sales.Sum(s => (decimal?)s.SalePrice) ?? 0m;

        ViewBag.TopArtworks = _context.Artworks
            .Include(a => a.Artist)
            .Include(a => a.Category)
            .OrderByDescending(a => a.EstimatedPrice)
            .Take(3)
            .ToList();

        ViewBag.LatestSales = _context.Sales
            .Include(s => s.Artwork).ThenInclude(a => a.Artist)
            .OrderByDescending(s => s.SaleDate)
            .Take(4)
            .ToList();

        return View();
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
        => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
