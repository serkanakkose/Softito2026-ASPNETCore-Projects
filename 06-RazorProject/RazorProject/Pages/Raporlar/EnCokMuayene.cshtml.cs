using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace RazorProject.Pages.Raporlar
{
    public class EnCokMuayeneModel : PageModel
    {
        private const string Conn =
            "Server=(localdb)\\MSSQLLocalDB;Database=VeterinerTakipDb;Integrated Security=true;TrustServerCertificate=true;";

        public class Row
        {
            public string HayvanAdi { get; set; } = "";
            public string Tur       { get; set; } = "";
            public string Cins      { get; set; } = "";
            public string SahipAdi  { get; set; } = "";
            public int    MuayeneSayisi { get; set; }
            public DateTime? SonMuayene { get; set; }
        }

        public List<Row> Liste { get; set; } = new();

        public void OnGet()
        {
            using var c = new SqlConnection(Conn);
            c.Open();

            const string sql = @"
                SELECT TOP 10
                    h.HayvanAdi,
                    h.Tur,
                    h.Cins,
                    s.AdSoyad           AS SahipAdi,
                    COUNT(m.Id)         AS MuayeneSayisi,
                    MAX(m.MuayeneTarihi) AS SonMuayene
                FROM Hayvanlar h
                LEFT JOIN Sahipler  s ON s.Id = h.SahipId
                LEFT JOIN Muayeneler m ON m.HayvanId = h.Id
                GROUP BY h.HayvanAdi, h.Tur, h.Cins, s.AdSoyad
                HAVING COUNT(m.Id) > 0
                ORDER BY MuayeneSayisi DESC";

            using var cmd = new SqlCommand(sql, c);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                Liste.Add(new Row
                {
                    HayvanAdi     = r.GetString(0),
                    Tur           = r.GetString(1),
                    Cins          = r.GetString(2),
                    SahipAdi      = r.IsDBNull(3) ? "-" : r.GetString(3),
                    MuayeneSayisi = r.GetInt32(4),
                    SonMuayene    = r.IsDBNull(5) ? null : r.GetDateTime(5)
                });
            }
        }
    }
}
