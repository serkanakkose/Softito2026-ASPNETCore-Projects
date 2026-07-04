using KatmanlıCfIlkProje.DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace KatmanlıCfIlkProje.Controllers
{
    [Authorize]
    public class PdfController : Controller
    {
        private readonly AppDbContext _db;
        public PdfController(AppDbContext db) { _db = db; }

        public IActionResult Index() => View();

        public async Task<IActionResult> RoomsPdf()
        {
            var rooms = await _db.Rooms.OrderBy(r => r.RoomNumber).ToListAsync();

            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("Hotel - Oda Listesi")
                            .FontSize(18).Bold().FontColor(Colors.Amber.Darken3);
                        col.Item().Text($"Olusturulma: {DateTime.Now:dd MMMM yyyy HH:mm}")
                            .FontSize(9).FontColor(Colors.Grey.Medium);
                    });

                    page.Content().PaddingTop(15).Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(1);
                            c.RelativeColumn(2);
                            c.RelativeColumn(2);
                            c.RelativeColumn(2);
                            c.RelativeColumn(2);
                        });

                        table.Header(h =>
                        {
                            h.Cell().Background(Colors.Amber.Darken3).Padding(6).Text("#").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Amber.Darken3).Padding(6).Text("Oda No").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Amber.Darken3).Padding(6).Text("Tip").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Amber.Darken3).Padding(6).Text("Gecelik").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Amber.Darken3).Padding(6).Text("Durum").FontColor(Colors.White).Bold();
                        });

                        foreach (var r in rooms)
                        {
                            table.Cell().Padding(5).Text(r.RoomId.ToString());
                            table.Cell().Padding(5).Text(r.RoomNumber ?? "-");
                            table.Cell().Padding(5).Text(r.RoomType ?? "-");
                            table.Cell().Padding(5).Text($"{r.PricePerNight:N0} TL");
                            table.Cell().Padding(5).Text(r.IsAvailable ? "Musait" : "Dolu");
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.CurrentPageNumber().FontSize(9);
                        x.Span(" / ").FontSize(9);
                        x.TotalPages().FontSize(9);
                    });
                });
            });

            var bytes = doc.GeneratePdf();
            return File(bytes, "application/pdf", $"rooms-{DateTime.Now:yyyyMMdd-HHmm}.pdf");
        }
    }
}
