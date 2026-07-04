using EczaneMvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace EczaneMvc.Controllers
{
    [Authorize]
    public class PdfController : Controller
    {
        private readonly IHttpClientFactory _http;
        public PdfController(IHttpClientFactory http) { _http = http; }

        public IActionResult Index() => View();

        public async Task<IActionResult> IlacListesi()
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync("api/Ilac/GetAll");
            var ilaclar = new List<Ilac>();
            if (response.IsSuccessStatusCode)
                ilaclar = JsonConvert.DeserializeObject<List<Ilac>>(await response.Content.ReadAsStringAsync()) ?? new();

            var bytes = GenerateTable(
                title: "Eczane - Ilac Listesi",
                columns: new[] { ("#", 0.6f), ("Ad", 3f), ("Kategori", 2f), ("Uretici", 2f), ("Barkod", 1.8f), ("Fiyat (TL)", 1.2f), ("Stok", 0.8f), ("Receteli", 1f) },
                rows: ilaclar.Select(i => new[]
                {
                    i.Id.ToString(),
                    i.Ad ?? "-",
                    i.KategoriAd ?? "-",
                    i.UreticiAd ?? "-",
                    i.Barkod ?? "-",
                    i.Fiyat.ToString("N2"),
                    i.StokAdedi.ToString(),
                    i.ReceteliMi ? "Evet" : "Hayir"
                }));
            return File(bytes, "application/pdf", $"ilac-listesi-{DateTime.Now:yyyyMMdd-HHmm}.pdf");
        }

        public async Task<IActionResult> SatisRaporu()
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync("api/Satis/GetAll");
            var satislar = new List<Satis>();
            if (response.IsSuccessStatusCode)
                satislar = JsonConvert.DeserializeObject<List<Satis>>(await response.Content.ReadAsStringAsync()) ?? new();

            var bytes = GenerateTable(
                title: $"Eczane - Satis Raporu  |  Toplam: {satislar.Sum(s => s.ToplamTutar):N0} TL  |  Adet: {satislar.Count}",
                columns: new[] { ("#", 0.6f), ("Tarih", 2f), ("Ilac", 3f), ("Musteri", 3f), ("Adet", 1f), ("Toplam (TL)", 1.5f) },
                rows: satislar.OrderByDescending(s => s.SatisTarihi).Select(s => new[]
                {
                    s.Id.ToString(),
                    s.SatisTarihi.ToString("dd.MM.yyyy"),
                    s.IlacAd ?? "-",
                    s.MusteriAd ?? "-",
                    s.Adet.ToString(),
                    s.ToplamTutar.ToString("N2")
                }));
            return File(bytes, "application/pdf", $"satis-raporu-{DateTime.Now:yyyyMMdd-HHmm}.pdf");
        }

        public async Task<IActionResult> MusteriListesi()
        {
            using var client = _http.CreateClient("EczaneApi");
            var response = await client.GetAsync("api/Musteri/GetAll");
            var musteriler = new List<Musteri>();
            if (response.IsSuccessStatusCode)
                musteriler = JsonConvert.DeserializeObject<List<Musteri>>(await response.Content.ReadAsStringAsync()) ?? new();

            var bytes = GenerateTable(
                title: "Eczane - Musteri Listesi",
                columns: new[] { ("#", 0.6f), ("Ad Soyad", 3f), ("Telefon", 2f), ("Email", 3f), ("Dogum Tarihi", 2f) },
                rows: musteriler.Select(m => new[]
                {
                    m.Id.ToString(),
                    m.AdSoyad ?? "-",
                    m.Telefon ?? "-",
                    m.Email ?? "-",
                    m.DogumTarihi.ToString("dd.MM.yyyy")
                }));
            return File(bytes, "application/pdf", $"musteri-listesi-{DateTime.Now:yyyyMMdd-HHmm}.pdf");
        }

        private byte[] GenerateTable(string title, (string Header, float Width)[] columns, IEnumerable<string[]> rows)
        {
            var rowList = rows.ToList();
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text(title).FontSize(16).Bold().FontColor(Colors.Teal.Darken3);
                        col.Item().Text($"Olusturulma: {DateTime.Now:dd MMMM yyyy HH:mm}")
                            .FontSize(9).FontColor(Colors.Grey.Medium);
                    });

                    page.Content().PaddingTop(12).Table(table =>
                    {
                        table.ColumnsDefinition(cd =>
                        {
                            foreach (var (_, w) in columns)
                                cd.RelativeColumn(w);
                        });

                        table.Header(h =>
                        {
                            foreach (var (header, _) in columns)
                                h.Cell().Background(Colors.Teal.Darken3).Padding(5).Text(header).FontColor(Colors.White).Bold();
                        });

                        foreach (var row in rowList)
                        {
                            for (var i = 0; i < row.Length; i++)
                                table.Cell().Padding(5).Text(row[i]);
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.CurrentPageNumber().FontSize(9);
                        x.Span(" / ").FontSize(9);
                        x.TotalPages().FontSize(9);
                    });
                });
            }).GeneratePdf();
        }
    }
}
