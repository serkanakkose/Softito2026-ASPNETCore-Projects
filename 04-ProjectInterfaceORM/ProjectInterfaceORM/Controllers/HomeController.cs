using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;
using ProjectInterfaceORM.Data.Context;
using ProjectInterfaceORM.Models;
using ProjectInterfaceORM.Models.Admin;

namespace ProjectInterfaceORM.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly ILogger<HomeController> _logger;

        public HomeController(AppDbContext context, IMemoryCache cache, ILogger<HomeController> logger)
        {
            _context = context;
            _cache = cache;
            _logger = logger;
        }

        [ResponseCache(Duration = 60, Location = ResponseCacheLocation.Any)]
        public async Task<IActionResult> Index()
        {
            const string cacheKey = "home_featured_branches";
            if (!_cache.TryGetValue(cacheKey, out List<Branch>? branches))
            {
                _logger.LogInformation("Branches cache MISS — DB'den çekiliyor");
                branches = await _context.Branches.Include(b => b.WorkspaceRooms).Take(6).ToListAsync();
                _cache.Set(cacheKey, branches, TimeSpan.FromMinutes(5));
            }
            else
            {
                _logger.LogInformation("Branches cache HIT");
            }
            return View(branches);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
