using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using RazorProject.Models;

namespace RazorProject.Pages.Muayeneler
{
    public class IndexModel : PageModel
    {
        public List<Muayene> listele { get; set; } = new List<Muayene>();

        public void OnGet()
        {
            string connectionString =
                "Server=(localdb)\\MSSQLLocalDB;Database=VeterinerTakipDb;Integrated Security=true;TrustServerCertificate=true;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "SELECT * FROM Muayeneler";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Muayene m = new Muayene
                            {
                                Id = reader.GetInt32(0),
                                HayvanId = reader.GetInt32(1),
                                MuayeneTarihi = reader.GetDateTime(2),
                                Sikayet = reader.GetString(3),
                                Tedavi = reader.GetString(4)
                            };

                            listele.Add(m);
                        }
                    }
                }
            }
        }
    }
}