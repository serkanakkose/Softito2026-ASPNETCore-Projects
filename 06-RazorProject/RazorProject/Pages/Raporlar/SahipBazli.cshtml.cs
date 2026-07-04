using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace RazorProject.Pages.Raporlar
{
    public class SahipBazliModel : PageModel
    {
        private const string Conn =
            "Server=(localdb)\\MSSQLLocalDB;Database=VeterinerTakipDb;Integrated Security=true;TrustServerCertificate=true;";

        public class Row
        {
            public string AdSoyad      { get; set; } = "";
            public string Telefon      { get; set; } = "";
            public int    HayvanSayisi { get; set; }
            public int    MuayeneSayisi{ get; set; }
        }

        public List<Row> Liste { get; set; } = new();

        public void OnGet()
        {
            using var c = new SqlConnection(Conn);
            c.Open();

            const string sql = @"
                SELECT  s.AdSoyad,
                        s.Telefon,
                        COUNT(DISTINCT h.Id) AS HayvanSayisi,
                        COUNT(m.Id)          AS MuayeneSayisi
                FROM Sahipler s
                LEFT JOIN Hayvanlar h ON h.SahipId = s.Id
                LEFT JOIN Muayeneler m ON m.HayvanId = h.Id
                GROUP BY s.AdSoyad, s.Telefon
                ORDER BY HayvanSayisi DESC, MuayeneSayisi DESC";

            using var cmd = new SqlCommand(sql, c);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                Liste.Add(new Row
                {
                    AdSoyad       = r.GetString(0),
                    Telefon       = r.IsDBNull(1) ? "-" : r.GetString(1),
                    HayvanSayisi  = r.GetInt32(2),
                    MuayeneSayisi = r.GetInt32(3)
                });
            }
        }
    }
}
