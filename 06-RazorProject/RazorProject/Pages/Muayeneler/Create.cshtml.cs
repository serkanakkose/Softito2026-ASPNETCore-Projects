using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using RazorProject.Models;

namespace RazorProject.Pages.Muayeneler
{
    public class CreateModel : PageModel
    {
        public Muayene muayenebilgi = new Muayene();

        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            muayenebilgi.HayvanId = Convert.ToInt32(Request.Form["HayvanId"]);
            muayenebilgi.MuayeneTarihi = Convert.ToDateTime(Request.Form["MuayeneTarihi"]);
            muayenebilgi.Sikayet = Request.Form["Sikayet"];
            muayenebilgi.Tedavi = Request.Form["Tedavi"];

            if (muayenebilgi.Sikayet.Length == 0 || muayenebilgi.Tedavi.Length == 0)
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

                    string sql = @"INSERT INTO Muayeneler
                    (HayvanId, MuayeneTarihi, Sikayet, Tedavi)
                    VALUES
                    (@HayvanId, @MuayeneTarihi, @Sikayet, @Tedavi)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@HayvanId", muayenebilgi.HayvanId);
                        command.Parameters.AddWithValue("@MuayeneTarihi", muayenebilgi.MuayeneTarihi);
                        command.Parameters.AddWithValue("@Sikayet", muayenebilgi.Sikayet);
                        command.Parameters.AddWithValue("@Tedavi", muayenebilgi.Tedavi);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return;
            }

            successMessage = "Muayene eklendi";
            Response.Redirect("/Muayeneler/Index");
        }
    }
}