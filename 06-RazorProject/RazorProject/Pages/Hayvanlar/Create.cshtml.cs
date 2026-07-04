using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using RazorProject.Models;

namespace RazorProject.Pages.Hayvanlar
{
    public class CreateModel : PageModel
    {
        public Hayvan hayvanbilgi = new Hayvan();

        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            hayvanbilgi.SahipId = Convert.ToInt32(Request.Form["SahipId"]);
            hayvanbilgi.HayvanAdi = Request.Form["HayvanAdi"];
            hayvanbilgi.Tur = Request.Form["Tur"];
            hayvanbilgi.Cins = Request.Form["Cins"];
            hayvanbilgi.Yas = Convert.ToInt32(Request.Form["Yas"]);

            if (hayvanbilgi.HayvanAdi.Length == 0)
            {
                errorMessage = "Tüm alanlar zorunludur";
                return;
            }

            try
            {
                string connectionString =
                    "Server=(localdb)\\MSSQLLocalDB;Database=VeterinerTakipDb;Integrated Security=true;TrustServerCertificate=true;";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"INSERT INTO Hayvanlar
                    (SahipId, HayvanAdi, Tur, Cins, Yas)
                    VALUES
                    (@SahipId, @HayvanAdi, @Tur, @Cins, @Yas)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@SahipId", hayvanbilgi.SahipId);
                        command.Parameters.AddWithValue("@HayvanAdi", hayvanbilgi.HayvanAdi);
                        command.Parameters.AddWithValue("@Tur", hayvanbilgi.Tur);
                        command.Parameters.AddWithValue("@Cins", hayvanbilgi.Cins);
                        command.Parameters.AddWithValue("@Yas", hayvanbilgi.Yas);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return;
            }

            successMessage = "Hayvan eklendi";
            Response.Redirect("/Hayvanlar/Index");
        }
    }
}