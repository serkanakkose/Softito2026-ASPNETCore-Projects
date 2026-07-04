using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorProject.Models;
using System.Data.SqlClient;

namespace RazorProject.Pages.Sahipler
{
    public class EditModel : PageModel
    {
        public Sahip sahipbilgi = new Sahip();
        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
            string connectionString =
                "Server=(localdb)\\MSSQLLocalDB;Database=VeterinerTakipDb;Integrated Security=true;TrustServerCertificate=true;";

            string ID = Request.Query["ID"];

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "SELECT * FROM Sahipler WHERE Id=@Id";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", ID);

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        sahipbilgi.Id = reader.GetInt32(0);
                        sahipbilgi.AdSoyad = reader.GetString(1);
                        sahipbilgi.Telefon = reader.GetString(2);
                        sahipbilgi.Adres = reader.GetString(3);
                    }
                }
            }
        }

        public void OnPost()
        {
            sahipbilgi.Id = Convert.ToInt32(Request.Form["Id"]);
            sahipbilgi.AdSoyad = Request.Form["AdSoyad"];
            sahipbilgi.Telefon = Request.Form["Telefon"];
            sahipbilgi.Adres = Request.Form["Adres"];

            try
            {
                string connectionString =
                    "Server=(localdb)\\MSSQLLocalDB;Database=VeterinerTakipDb;Integrated Security=true;TrustServerCertificate=true;";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "UPDATE Sahipler SET AdSoyad=@AdSoyad, Telefon=@Telefon, Adres=@Adres WHERE Id=@Id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@AdSoyad", sahipbilgi.AdSoyad);
                        command.Parameters.AddWithValue("@Telefon", sahipbilgi.Telefon);
                        command.Parameters.AddWithValue("@Adres", sahipbilgi.Adres);
                        command.Parameters.AddWithValue("@Id", sahipbilgi.Id);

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
            Response.Redirect("/Sahipler/Index");
        }
    }
}