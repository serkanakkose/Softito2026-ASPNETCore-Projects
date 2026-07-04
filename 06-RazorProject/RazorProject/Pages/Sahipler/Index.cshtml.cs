using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorProject.Models;
using System.Data.SqlClient;

namespace RazorProject.Pages.Sahipler
{
    public class IndexModel : PageModel
    {
        public List<Sahip> listele { get; set; } = new List<Sahip>();

        public void OnGet()
        {
            string connectionString =
                "Server=(localdb)\\MSSQLLocalDB;Database=VeterinerTakipDb;Integrated Security=true;TrustServerCertificate=true;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "SELECT * FROM Sahipler";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Sahip sahip = new Sahip
                            {
                                Id = reader.GetInt32(0),
                                AdSoyad = reader.IsDBNull(1) ? "" : reader.GetString(1),
                                Telefon = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                Adres = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            };

                            listele.Add(sahip);
                        }
                    }
                }
            }
        }
    }
}