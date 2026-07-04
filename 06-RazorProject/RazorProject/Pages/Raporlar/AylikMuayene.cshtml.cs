using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace RazorProject.Pages.Raporlar
{
    public class AylikMuayeneModel : PageModel
    {
        private const string Conn =
            "Server=(localdb)\\MSSQLLocalDB;Database=VeterinerTakipDb;Integrated Security=true;TrustServerCertificate=true;";

        public class Row
        {
            public int Yil   { get; set; }
            public int Ay    { get; set; }
            public int Adet  { get; set; }
            public string AyAdi => new[] { "", "Oca", "Sub", "Mar", "Nis", "May", "Haz", "Tem", "Agu", "Eyl", "Eki", "Kas", "Ara" }[Ay];
        }

        public List<Row> Liste { get; set; } = new();
        public int MaxAdet { get; set; }
        public int Toplam { get; set; }

        public void OnGet()
        {
            using var c = new SqlConnection(Conn);
            c.Open();

            const string sql = @"
                SELECT YEAR(MuayeneTarihi) AS Yil,
                       MONTH(MuayeneTarihi) AS Ay,
                       COUNT(*) AS Adet
                FROM Muayeneler
                WHERE MuayeneTarihi >= DATEADD(MONTH, -11, CAST(GETDATE() AS DATE))
                GROUP BY YEAR(MuayeneTarihi), MONTH(MuayeneTarihi)
                ORDER BY Yil, Ay";

            using var cmd = new SqlCommand(sql, c);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                Liste.Add(new Row
                {
                    Yil  = r.GetInt32(0),
                    Ay   = r.GetInt32(1),
                    Adet = r.GetInt32(2)
                });
            }

            MaxAdet = Liste.Count > 0 ? Liste.Max(x => x.Adet) : 0;
            Toplam  = Liste.Sum(x => x.Adet);
        }
    }
}
