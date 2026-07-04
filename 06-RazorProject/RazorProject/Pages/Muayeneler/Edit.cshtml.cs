using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using RazorProject.Models;

namespace RazorProject.Pages.Muayeneler
{
    public class EditModel : PageModel
    {
        public Muayene muayenebilgi = new Muayene();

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

                string sql = "SELECT * FROM Muayeneler WHERE Id=@Id";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", ID);

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        muayenebilgi.Id = reader.GetInt32(0);
                        muayenebilgi.HayvanId = reader.GetInt32(1);
                        muayenebilgi.MuayeneTarihi = reader.GetDateTime(2);
                        muayenebilgi.Sikayet = reader.GetString(3);
                        muayenebilgi.Tedavi = reader.GetString(4);
                    }
                }
            }
        }

        public void OnPost()
        {
            muayenebilgi.Id = Convert.ToInt32(Request.Form["Id"]);
            muayenebilgi.HayvanId = Convert.ToInt32(Request.Form["HayvanId"]);
            muayenebilgi.MuayeneTarihi = Convert.ToDateTime(Request.Form["MuayeneTarihi"]);
            muayenebilgi.Sikayet = Request.Form["Sikayet"];
            muayenebilgi.Tedavi = Request.Form["Tedavi"];

            try
            {
                string connectionString =
                    "Server=(localdb)\\MSSQLLocalDB;Database=VeterinerTakipDb;Integrated Security=true;TrustServerCertificate=true;";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"UPDATE Muayeneler SET
                    HayvanId=@HayvanId,
                    MuayeneTarihi=@MuayeneTarihi,
                    Sikayet=@Sikayet,
                    Tedavi=@Tedavi
                    WHERE Id=@Id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@HayvanId", muayenebilgi.HayvanId);
                        command.Parameters.AddWithValue("@MuayeneTarihi", muayenebilgi.MuayeneTarihi);
                        command.Parameters.AddWithValue("@Sikayet", muayenebilgi.Sikayet);
                        command.Parameters.AddWithValue("@Tedavi", muayenebilgi.Tedavi);
                        command.Parameters.AddWithValue("@Id", muayenebilgi.Id);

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
            Response.Redirect("/Muayeneler/Index");
        }
    }
}