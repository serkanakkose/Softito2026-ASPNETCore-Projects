using Microsoft.AspNetCore.Mvc;
using JQueryCFproject.Models;

namespace JQueryCFproject.Controllers
{
    public class ReportController : Controller
    {
        private readonly AppDbContext _context;

        public ReportController(AppDbContext context)
        {
            _context = context;
        }

        // Rapor menüsü
        public IActionResult Index()
        {
            ViewBag.TotalLogs   = _context.DisposalLogs.Count();
            ViewBag.TotalWeight = _context.DisposalLogs.Sum(x => (double?)x.Weight) ?? 0;
            ViewBag.CenterCount = _context.RecycleCenters.Count();
            ViewBag.WasteTypes  = _context.WasteTypes.Count();
            return View();
        }

        // Atık tipine göre toplam kg + puan toplamı
        public IActionResult WasteByType()
        {
            var wasteTypePoints = _context.WasteTypes
                .ToDictionary(w => w.Name, w => w.PointPerKg);

            var data = _context.DisposalLogs
                .GroupBy(d => d.WasteType)
                .Select(g => new
                {
                    WasteType   = g.Key,
                    TotalWeight = g.Sum(x => x.Weight),
                    LogCount    = g.Count()
                })
                .OrderByDescending(x => x.TotalWeight)
                .ToList()
                .Select(x => new
                {
                    x.WasteType,
                    x.TotalWeight,
                    x.LogCount,
                    PointPerKg  = wasteTypePoints.GetValueOrDefault(x.WasteType, 0),
                    TotalPoints = (int)(x.TotalWeight * wasteTypePoints.GetValueOrDefault(x.WasteType, 0))
                })
                .ToList();

            ViewBag.Data = data;
            return View();
        }

        // Merkez bazlı toplam atık + kapasite kullanım
        public IActionResult CenterReport()
        {
            var capacities = _context.RecycleCenters
                .ToDictionary(c => c.CenterName, c => new { c.Location, c.DailyCapacityKg });

            var data = _context.DisposalLogs
                .GroupBy(d => d.CenterName)
                .Select(g => new
                {
                    CenterName  = g.Key,
                    TotalWeight = g.Sum(x => x.Weight),
                    LogCount    = g.Count()
                })
                .OrderByDescending(x => x.TotalWeight)
                .ToList()
                .Select(x =>
                {
                    capacities.TryGetValue(x.CenterName, out var info);
                    var capacity = info?.DailyCapacityKg ?? 0;
                    return new
                    {
                        x.CenterName,
                        Location    = info?.Location ?? "-",
                        x.TotalWeight,
                        x.LogCount,
                        Capacity    = capacity,
                        UsagePct    = capacity > 0 ? (x.TotalWeight / capacity) * 100 : 0
                    };
                })
                .ToList();

            ViewBag.Data = data;
            return View();
        }

        // En çok atık getiren üyeler (ilk 10)
        public IActionResult TopMembers()
        {
            var data = _context.DisposalLogs
                .GroupBy(d => d.MemberName)
                .Select(g => new
                {
                    MemberName  = g.Key,
                    TotalWeight = g.Sum(x => x.Weight),
                    LogCount    = g.Count()
                })
                .OrderByDescending(x => x.TotalWeight)
                .Take(10)
                .ToList();

            ViewBag.Data = data;
            return View();
        }

        // Aylık trend - son 12 ay
        public IActionResult MonthlyTrend()
        {
            var since = DateTime.Now.AddMonths(-11).Date;
            var raw = _context.DisposalLogs
                .Where(d => d.DisposalDate >= since)
                .ToList();

            var data = raw
                .GroupBy(d => new { d.DisposalDate.Year, d.DisposalDate.Month })
                .Select(g => new
                {
                    Year        = g.Key.Year,
                    Month       = g.Key.Month,
                    TotalWeight = g.Sum(x => x.Weight),
                    LogCount    = g.Count()
                })
                .OrderBy(x => x.Year).ThenBy(x => x.Month)
                .ToList();

            ViewBag.Data = data;
            ViewBag.MaxWeight = data.Count > 0 ? data.Max(x => x.TotalWeight) : 0;
            return View();
        }
    }
}
