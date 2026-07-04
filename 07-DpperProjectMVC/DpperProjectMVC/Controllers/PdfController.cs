using DpperProjectMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace DpperProjectMVC.Controllers
{
    [Authorize]
    public class PdfController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult TasksPdf()
        {
            // Domain verisi Dapper + stored proc ile çekiliyor (mevcut örüntü)
            var tasks = Context.Listeleme<TaskModel>("TaskViewAll").ToList();

            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("TaskFlow - Gorev Listesi Raporu")
                            .FontSize(18).Bold().FontColor(Colors.Indigo.Darken3);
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
                            h.Cell().Background(Colors.Indigo.Darken3).Padding(6).Text("#").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Indigo.Darken3).Padding(6).Text("Baslik").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Indigo.Darken3).Padding(6).Text("Proje").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Indigo.Darken3).Padding(6).Text("Atanan").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Indigo.Darken3).Padding(6).Text("Durum").FontColor(Colors.White).Bold();
                        });

                        foreach (var t in tasks)
                        {
                            table.Cell().Padding(5).Text(t.TaskId.ToString());
                            table.Cell().Padding(5).Text(t.TaskTitle ?? "-");
                            table.Cell().Padding(5).Text(t.ProjectName ?? "-");
                            table.Cell().Padding(5).Text(t.FullName ?? "-");
                            table.Cell().Padding(5).Text(t.StatusName ?? "-");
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
            return File(bytes, "application/pdf", $"tasks-{DateTime.Now:yyyyMMdd-HHmm}.pdf");
        }
    }
}
