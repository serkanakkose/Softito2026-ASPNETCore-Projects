using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace RazorProject.Pages.Raporlar
{
    public class TurDagilimiModel : PageModel
    {
        private const string Conn =
            "Server=(localdb)\\MSSQLLocalDB;Database=VeterinerTakipDb;Integrated Security=true;TrustServerCertificate=true;";

        public class Row
        {
            public string Tur { get; set; } = "";
            public int Adet { get; set; }
            public double Yuzde { get; set; }
        }

        public List<Row> Liste { get; set; } = new();
        public int Toplam { get; set; }

        public void OnGet()
        {
            using var c = new SqlConnection(Conn);
            c.Open();

            const string sql = @"
                SELECT Tur, COUNT(*) AS Adet
                FROM Hayvanlar
                GROUP BY Tur
                ORDER BY Adet DESC";

            using (var cmd = new SqlCommand(sql, c))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    Liste.Add(new Row
                    {
                        Tur  = r.GetString(0),
                        Adet = r.GetInt32(1)
                    });
                }
            }

            Toplam = Liste.Sum(x => x.Adet);
            foreach (var row in Liste)
            {
                row.Yuzde = Toplam > 0 ? (row.Adet * 100.0 / Toplam) : 0;
            }
        }
    }
}
