using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectInterfaceORM.Data.Context;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ProjectInterfaceORM.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ReportsController> _logger;

        public ReportsController(AppDbContext context, ILogger<ReportsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.ReservationCount = await _context.Reservations.CountAsync();
            ViewBag.RoomCount = await _context.WorkspaceRooms.CountAsync();
            ViewBag.UserCount = await _context.Users.CountAsync();
            ViewBag.TotalRevenue = await _context.Reservations
                .Where(r => r.IsApproved)
                .SumAsync(r => (decimal?)r.TotalPrice) ?? 0;
            return View();
        }

        // ============ EXCEL EXPORT ============
        public async Task<IActionResult> ReservationsExcel()
        {
            var reservations = await _context.Reservations
                .Include(r => r.AppUser)
                .Include(r => r.WorkspaceRoom)
                    .ThenInclude(w => w.Branch)
                .OrderByDescending(r => r.ReservationDate)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Rezervasyonlar");

            ws.Cell(1, 1).Value = "ID";
            ws.Cell(1, 2).Value = "Kullanıcı";
            ws.Cell(1, 3).Value = "Email";
            ws.Cell(1, 4).Value = "Şube";
            ws.Cell(1, 5).Value = "Oda";
            ws.Cell(1, 6).Value = "Tarih";
            ws.Cell(1, 7).Value = "Başlangıç";
            ws.Cell(1, 8).Value = "Bitiş";
            ws.Cell(1, 9).Value = "Toplam (₺)";
            ws.Cell(1, 10).Value = "Onaylı";

            var header = ws.Range(1, 1, 1, 10);
            header.Style.Font.Bold = true;
            header.Style.Fill.BackgroundColor = XLColor.DarkBlue;
            header.Style.Font.FontColor = XLColor.White;

            int row = 2;
            foreach (var r in reservations)
            {
                ws.Cell(row, 1).Value = r.Id;
                ws.Cell(row, 2).Value = r.AppUser?.FullName ?? "-";
                ws.Cell(row, 3).Value = r.AppUser?.Email ?? "-";
                ws.Cell(row, 4).Value = r.WorkspaceRoom?.Branch?.Name ?? "-";
                ws.Cell(row, 5).Value = r.WorkspaceRoom?.RoomName ?? "-";
                ws.Cell(row, 6).Value = r.ReservationDate;
                ws.Cell(row, 7).Value = r.StartTime.ToString();
                ws.Cell(row, 8).Value = r.EndTime.ToString();
                ws.Cell(row, 9).Value = r.TotalPrice;
                ws.Cell(row, 10).Value = r.IsApproved ? "Evet" : "Hayır";
                row++;
            }

            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            _logger.LogInformation("Rezervasyon Excel raporu üretildi ({Count} kayıt)", reservations.Count);

            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"rezervasyonlar-{DateTime.Now:yyyyMMdd-HHmm}.xlsx");
        }

        // ============ PDF EXPORT ============
        public async Task<IActionResult> ReservationsPdf()
        {
            var reservations = await _context.Reservations
                .Include(r => r.AppUser)
                .Include(r => r.WorkspaceRoom)
                    .ThenInclude(w => w.Branch)
                .OrderByDescending(r => r.ReservationDate)
                .ToListAsync();

            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(28);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("ProjectInterfaceORM — Rezervasyon Raporu")
                            .FontSize(18).SemiBold().FontColor(Colors.Blue.Darken3);
                        col.Item().Text($"Oluşturma: {DateTime.Now:dd.MM.yyyy HH:mm}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                    });

                    page.Content().PaddingVertical(10).Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.ConstantColumn(30);
                            c.RelativeColumn(2);
                            c.RelativeColumn(2);
                            c.RelativeColumn(2);
                            c.ConstantColumn(75);
                            c.ConstantColumn(50);
                            c.ConstantColumn(50);
                            c.ConstantColumn(75);
                            c.ConstantColumn(50);
                        });

                        table.Header(h =>
                        {
                            string[] headers = { "#", "Kullanıcı", "Şube", "Oda", "Tarih", "Baş.", "Bit.", "Toplam", "Onay" };
                            foreach (var t in headers)
                                h.Cell().Background(Colors.Blue.Darken3).Padding(5)
                                    .Text(t).FontColor(Colors.White).SemiBold();
                        });

                        int i = 0;
                        foreach (var r in reservations)
                        {
                            var bg = (i++ % 2 == 0) ? Colors.Grey.Lighten4 : Colors.White;
                            table.Cell().Background(bg).Padding(4).Text(r.Id.ToString());
                            table.Cell().Background(bg).Padding(4).Text(r.AppUser?.FullName ?? "-");
                            table.Cell().Background(bg).Padding(4).Text(r.WorkspaceRoom?.Branch?.Name ?? "-");
                            table.Cell().Background(bg).Padding(4).Text(r.WorkspaceRoom?.RoomName ?? "-");
                            table.Cell().Background(bg).Padding(4).Text(r.ReservationDate.ToString("dd.MM.yyyy"));
                            table.Cell().Background(bg).Padding(4).Text(r.StartTime.ToString(@"hh\:mm"));
                            table.Cell().Background(bg).Padding(4).Text(r.EndTime.ToString(@"hh\:mm"));
                            table.Cell().Background(bg).Padding(4).Text($"{r.TotalPrice:C}");
                            table.Cell().Background(bg).Padding(4).Text(r.IsApproved ? "✓" : "—");
                        }
                    });

                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.Span("Sayfa ");
                        t.CurrentPageNumber();
                        t.Span(" / ");
                        t.TotalPages();
                    });
                });
            }).GeneratePdf();

            _logger.LogInformation("Rezervasyon PDF raporu üretildi ({Count} kayıt)", reservations.Count);
            return File(pdfBytes, "application/pdf", $"rezervasyonlar-{DateTime.Now:yyyyMMdd-HHmm}.pdf");
        }
    }
}
