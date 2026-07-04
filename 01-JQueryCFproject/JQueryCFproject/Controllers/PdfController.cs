using JQueryCFproject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace JQueryCFproject.Controllers
{
    [Authorize]
    public class PdfController : Controller
    {
        private readonly AppDbContext _db;

        public PdfController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index() => View();

        public async Task<IActionResult> DisposalLogsPdf()
        {
            var logs = await _db.DisposalLogs
                .OrderByDescending(l => l.DisposalDate)
                .ToListAsync();

            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("GreenCycle - Atik Kayitlari Raporu")
                            .FontSize(18).Bold().FontColor(Colors.Green.Darken3);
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
                            c.RelativeColumn(1);
                        });

                        table.Header(h =>
                        {
                            h.Cell().Background(Colors.Green.Darken3).Padding(6).Text("Tarih").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Green.Darken3).Padding(6).Text("Uye").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Green.Darken3).Padding(6).Text("Merkez").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Green.Darken3).Padding(6).Text("Atik Tipi").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Green.Darken3).Padding(6).Text("Miktar (kg)").FontColor(Colors.White).Bold();
                        });

                        foreach (var l in logs)
                        {
                            table.Cell().Padding(5).Text(l.DisposalDate.ToString("dd.MM.yyyy"));
                            table.Cell().Padding(5).Text(l.MemberName ?? "-");
                            table.Cell().Padding(5).Text(l.CenterName ?? "-");
                            table.Cell().Padding(5).Text(l.WasteType ?? "-");
                            table.Cell().Padding(5).Text(l.Weight.ToString("N1"));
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
            return File(bytes, "application/pdf", $"disposal-logs-{DateTime.Now:yyyyMMdd-HHmm}.pdf");
        }
    }
}
