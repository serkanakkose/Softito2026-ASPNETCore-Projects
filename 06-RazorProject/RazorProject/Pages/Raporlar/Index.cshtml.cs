using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace RazorProject.Pages.Raporlar
{
    public class IndexModel : PageModel
    {
        private const string Conn =
            "Server=(localdb)\\MSSQLLocalDB;Database=VeterinerTakipDb;Integrated Security=true;TrustServerCertificate=true;";

        public int SahipSayisi { get; set; }
        public int HayvanSayisi { get; set; }
        public int MuayeneSayisi { get; set; }
        public int TurSayisi { get; set; }

        public void OnGet()
        {
            using var c = new SqlConnection(Conn);
            c.Open();

            SahipSayisi   = (int)new SqlCommand("SELECT COUNT(*) FROM Sahipler", c).ExecuteScalar();
            HayvanSayisi  = (int)new SqlCommand("SELECT COUNT(*) FROM Hayvanlar", c).ExecuteScalar();
            MuayeneSayisi = (int)new SqlCommand("SELECT COUNT(*) FROM Muayeneler", c).ExecuteScalar();
            TurSayisi     = (int)new SqlCommand("SELECT COUNT(DISTINCT Tur) FROM Hayvanlar", c).ExecuteScalar();
        }
    }
}
