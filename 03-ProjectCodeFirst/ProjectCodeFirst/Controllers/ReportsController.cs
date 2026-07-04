using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectCodeFirst.Models;

namespace ProjectCodeFirst.Controllers;

public class ReportsController : Controller
{
    private readonly ArtGalleryDbContext dbcontext;

    public ReportsController(ArtGalleryDbContext dbcontext)
    {
        this.dbcontext = dbcontext;
    }

    // Ana rapor merkezi
    public IActionResult Index()
    {
        ViewBag.Artists = dbcontext.Artists.ToList();
        ViewBag.Categories = dbcontext.Categories.ToList();
        return View();
    }

    // 1-En pahalı 10 eser
    public IActionResult MostExpensiveArtworks()
    {
        var values = dbcontext.Artworks
            .Include(x => x.Artist)
            .Include(x => x.Category)
            .OrderByDescending(x => x.EstimatedPrice)
            .Take(10)
            .ToList();

        return View(values);
    }

    // 2-En çok satan sanatçılar
    public IActionResult TopSellingArtists()
    {
        var values = dbcontext.Sales
            .GroupBy(x => x.Artwork.Artist.FullName)
            .Select(g => new
            {
                ArtistName = g.Key,
                SaleCount = g.Count(),
                TotalRevenue = g.Sum(s => s.SalePrice)
            })
            .OrderByDescending(x => x.TotalRevenue)
            .ToList();

        ViewBag.Values = values;
        return View();
    }

    // 3-Kategoriye göre eser sayısı
    public IActionResult ArtworksByCategory()
    {
        var values = dbcontext.Categories
            .Select(c => new
            {
                CategoryName = c.Name,
                ArtworkCount = c.Artworks.Count(),
                AvgPrice = c.Artworks.Any() ? c.Artworks.Average(a => a.EstimatedPrice) : 0m
            })
            .OrderByDescending(x => x.ArtworkCount)
            .ToList();

        ViewBag.Values = values;
        return View();
    }

    // 4-Tarih aralığına göre satışlar
    public IActionResult SalesByDate(DateOnly? startDate, DateOnly? endDate)
    {
        var query = dbcontext.Sales
            .Include(s => s.Artwork).ThenInclude(a => a.Artist)
            .AsQueryable();

        if (startDate.HasValue && endDate.HasValue)
        {
            query = query.Where(x => x.SaleDate >= startDate && x.SaleDate <= endDate);
        }

        return View(query.OrderByDescending(x => x.SaleDate).ToList());
    }

    // 5-Sanatçıya göre eserler
    public IActionResult ArtworksByArtist(int? artistId)
    {
        ViewBag.Artists = dbcontext.Artists.ToList();

        var query = dbcontext.Artworks
            .Include(x => x.Artist)
            .Include(x => x.Category)
            .AsQueryable();

        if (artistId.HasValue)
        {
            query = query.Where(x => x.ArtistId == artistId);
        }

        return View(query.ToList());
    }

    // 6-Fiyat aralığına göre eserler
    public IActionResult ArtworksByPrice(decimal? minPrice, decimal? maxPrice)
    {
        var query = dbcontext.Artworks
            .Include(x => x.Artist)
            .Include(x => x.Category)
            .AsQueryable();

        if (minPrice.HasValue) query = query.Where(x => x.EstimatedPrice >= minPrice);
        if (maxPrice.HasValue) query = query.Where(x => x.EstimatedPrice <= maxPrice);

        var values = query.Select(x => new
        {
            ArtistName = x.Artist.FullName,
            CategoryName = x.Category.Name,
            Title = x.Title,
            Year = x.Year,
            EstimatedPrice = x.EstimatedPrice
        }).ToList();

        ViewBag.Values = values;
        return View();
    }
}
