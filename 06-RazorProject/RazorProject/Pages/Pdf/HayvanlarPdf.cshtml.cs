using System.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using RazorProject.Models;

namespace RazorProject.Pages.Pdf
{
    [Authorize]
    public class HayvanlarPdfModel : PageModel
    {
        private readonly IConfiguration _config;
        public HayvanlarPdfModel(IConfiguration config) { _config = config; }

        public IActionResult OnGet()
        {
            var hayvanlar = new List<Hayvan>();
            var connStr = _config.GetConnectionString("DefaultConnection")
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=VeterinerTakipDb;Integrated Security=true;TrustServerCertificate=true;";

            try
            {
                using var conn = new SqlConnection(connStr);
                conn.Open();
                using var cmd = new SqlCommand("SELECT Id, SahipId, HayvanAdi, Tur, Cins, Yas FROM Hayvanlar", conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    hayvanlar.Add(new Hayvan
                    {
                        Id = reader.GetInt32(0),
                        SahipId = reader.GetInt32(1),
                        HayvanAdi = reader.GetString(2),
                        Tur = reader.GetString(3),
                        Cins = reader.GetString(4),
                        Yas = reader.GetInt32(5)
                    });
                }
            }
            catch { /* Hayvanlar tablosu yoksa boş listeyle devam */ }

            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("VetTrack - Hayvan Listesi")
                            .FontSize(18).Bold().FontColor(Colors.Purple.Darken3);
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
                            h.Cell().Background(Colors.Purple.Darken3).Padding(6).Text("#").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Purple.Darken3).Padding(6).Text("Adi").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Purple.Darken3).Padding(6).Text("Tur").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Purple.Darken3).Padding(6).Text("Cins").FontColor(Colors.White).Bold();
                            h.Cell().Background(Colors.Purple.Darken3).Padding(6).Text("Yas").FontColor(Colors.White).Bold();
                        });

                        foreach (var h in hayvanlar)
                        {
                            table.Cell().Padding(5).Text(h.Id.ToString());
                            table.Cell().Padding(5).Text(h.HayvanAdi ?? "-");
                            table.Cell().Padding(5).Text(h.Tur ?? "-");
                            table.Cell().Padding(5).Text(h.Cins ?? "-");
                            table.Cell().Padding(5).Text(h.Yas.ToString());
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
            return File(bytes, "application/pdf", $"hayvanlar-{DateTime.Now:yyyyMMdd-HHmm}.pdf");
        }
    }
}
