using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MountainClubMVC.Models;
using Newtonsoft.Json;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace MountainClubMVC.Controllers
{
    [Authorize]
    public class PdfController : Controller
    {
        public IActionResult Index() => View();

        public async Task<IActionResult> MountainsPdf()
        {
            List<Mountains> mountains = new();
            try
            {
                using var client = new HttpClient();
                var json = await client.GetStringAsync("https://localhost:7293/api/Mountains/GetMountains");
                mountains = JsonConvert.DeserializeObject<List<Mountains>>(json) ?? new List<Mountains>();
            }
            catch { /* API kapalı olabilir — boş liste ile devam */ }

            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("Mountain Club - Zirve Listesi")
                            .FontSize(18).Bold().FontColor(Colors.Blue.Darken3);
                        col.Item().Text($"Olusturulma: {DateTime.Now:dd MMMM yyyy HH:mm}")
                            .FontSize(9).FontColor(Colors.Grey.Medium);
                    });

                    page.Content().PaddingTop(15).Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(1);
                            c.RelativeColumn(3);
                            c.RelativeColumn(2);
                            c.RelativeColumn(2);
                            c.RelativeColumn(2);
                        });

                        table.Header(h =>
                        {
                            h.Cell().Background(Colors.Blue.Darken3).Padding(6).Text("#").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Blue.Darken3).Padding(6).Text("Dag Adi").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Blue.Darken3).Padding(6).Text("Ulke").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Blue.Darken3).Padding(6).Text("Yukseklik (m)").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Blue.Darken3).Padding(6).Text("Zorluk").FontColor(Colors.White).Bold();
                        });

                        foreach (var m in mountains.OrderByDescending(x => x.Height))
                        {
                            table.Cell().Padding(5).Text(m.MountainId.ToString());
                            table.Cell().Padding(5).Text(m.MountainName ?? "-");
                            table.Cell().Padding(5).Text(m.Country ?? "-");
                            table.Cell().Padding(5).Text(m.Height.ToString("N0"));
                            table.Cell().Padding(5).Text(m.DifficultyLevel ?? "-");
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
            return File(bytes, "application/pdf", $"mountains-{DateTime.Now:yyyyMMdd-HHmm}.pdf");
        }
    }
}
