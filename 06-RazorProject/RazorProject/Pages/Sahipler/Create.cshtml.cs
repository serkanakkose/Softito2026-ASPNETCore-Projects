using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorProject.Models;
using System.Data.SqlClient;

namespace RazorProject.Pages.Sahipler
{
    public class CreateModel : PageModel
    {
        public Sahip sahipbilgi = new Sahip();
        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            sahipbilgi.AdSoyad = Request.Form["AdSoyad"];
            sahipbilgi.Telefon = Request.Form["Telefon"];
            sahipbilgi.Adres = Request.Form["Adres"];

            if (sahipbilgi.AdSoyad.Length == 0 ||
                sahipbilgi.Telefon.Length == 0 ||
                sahipbilgi.Adres.Length == 0)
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

                    string sql = "INSERT INTO Sahipler (AdSoyad, Telefon, Adres) VALUES (@AdSoyad, @Telefon, @Adres)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@AdSoyad", sahipbilgi.AdSoyad);
                        command.Parameters.AddWithValue("@Telefon", sahipbilgi.Telefon);
                        command.Parameters.AddWithValue("@Adres", sahipbilgi.Adres);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return;
            }

            successMessage = "Kayıt başarılı";
            Response.Redirect("/Sahipler/Index");
        }
    }
}