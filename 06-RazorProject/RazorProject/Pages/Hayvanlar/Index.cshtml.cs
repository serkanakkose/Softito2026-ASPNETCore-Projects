using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using RazorProject.Models;

namespace RazorProject.Pages.Hayvanlar
{
    public class IndexModel : PageModel
    {
        public List<Hayvan> listele { get; set; } = new List<Hayvan>();

        public void OnGet()
        {
            string connectionString =
                "Server=(localdb)\\MSSQLLocalDB;Database=VeterinerTakipDb;Integrated Security=true;TrustServerCertificate=true;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "SELECT * FROM Hayvanlar";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Hayvan h = new Hayvan
                            {
                                Id = reader.GetInt32(0),
                                SahipId = reader.GetInt32(1),
                                HayvanAdi = reader.GetString(2),
                                Tur = reader.GetString(3),
                                Cins = reader.GetString(4),
                                Yas = reader.GetInt32(5)
                            };

                            listele.Add(h);
                        }
                    }
                }
            }
        }
    }
}