using System.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorProject.Pages.Sahipler
{
    public class DeleteModel : PageModel
    {
        public void OnGet()
        {
            string connectionString =
                "Server=(localdb)\\MSSQLLocalDB;Database=VeterinerTakipDb;Integrated Security=true;TrustServerCertificate=true;";

            string ID = Request.Query["ID"];

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "DELETE FROM Sahipler WHERE Id=@Id";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", ID);
                    command.ExecuteNonQuery();
                }
            }

            Response.Redirect("/Sahipler/Index");
        }
    }
}