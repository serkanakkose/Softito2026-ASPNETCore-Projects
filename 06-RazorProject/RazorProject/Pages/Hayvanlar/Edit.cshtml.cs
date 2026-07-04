using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using RazorProject.Models;

namespace RazorProject.Pages.Hayvanlar
{
    public class EditModel : PageModel
    {
        public Hayvan hayvanbilgi = new Hayvan();

        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
            string connectionString =
                "Server=(localdb)\\MSSQLLocalDB;Database=VeterinerTakipDb;Integrated Security=true;TrustServerCertificate=true;";

            int ID = Convert.ToInt32(Request.Query["ID"]);

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "SELECT * FROM Hayvanlar WHERE Id=@Id";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", ID);

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        hayvanbilgi.Id = reader.GetInt32(0);
                        hayvanbilgi.SahipId = reader.GetInt32(1);
                        hayvanbilgi.HayvanAdi = reader.GetString(2);
                        hayvanbilgi.Tur = reader.GetString(3);
                        hayvanbilgi.Cins = reader.GetString(4);
                        hayvanbilgi.Yas = reader.GetInt32(5);
                    }
                }
            }
        }

        public void OnPost()
        {
            hayvanbilgi.Id = Convert.ToInt32(Request.Form["Id"]);
            hayvanbilgi.SahipId = Convert.ToInt32(Request.Form["SahipId"]);
            hayvanbilgi.HayvanAdi = Request.Form["HayvanAdi"];
            hayvanbilgi.Tur = Request.Form["Tur"];
            hayvanbilgi.Cins = Request.Form["Cins"];
            hayvanbilgi.Yas = Convert.ToInt32(Request.Form["Yas"]);

            try
            {
                string connectionString =
                    "Server=(localdb)\\MSSQLLocalDB;Database=VeterinerTakipDb;Integrated Security=true;TrustServerCertificate=true;";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"UPDATE Hayvanlar SET
                    SahipId=@SahipId,
                    HayvanAdi=@HayvanAdi,
                    Tur=@Tur,
                    Cins=@Cins,
                    Yas=@Yas
                    WHERE Id=@Id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@SahipId", hayvanbilgi.SahipId);
                        command.Parameters.AddWithValue("@HayvanAdi", hayvanbilgi.HayvanAdi);
                        command.Parameters.AddWithValue("@Tur", hayvanbilgi.Tur);
                        command.Parameters.AddWithValue("@Cins", hayvanbilgi.Cins);
                        command.Parameters.AddWithValue("@Yas", hayvanbilgi.Yas);
                        command.Parameters.AddWithValue("@Id", hayvanbilgi.Id);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return;
            }

            successMessage = "Güncelleme başarılı";
            Response.Redirect("/Hayvanlar/Index");
        }
    }
}