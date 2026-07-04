using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace RazorProject.Data
{
    public class AuthUser
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
    }

    // ADO.NET tabanlı basit auth katmanı — proje deseni ile uyumlu
    public class AuthService
    {
        private readonly string _connectionString;

        public AuthService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void EnsureSchemaAndSeed()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using (var cmd = new SqlCommand(@"
                IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AuthUsers')
                BEGIN
                    CREATE TABLE AuthUsers (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        Email NVARCHAR(200) NOT NULL UNIQUE,
                        FullName NVARCHAR(200) NOT NULL,
                        PasswordHash NVARCHAR(500) NOT NULL,
                        Role NVARCHAR(50) NOT NULL DEFAULT 'User'
                    );
                END", conn))
            {
                cmd.ExecuteNonQuery();
            }

            if (GetByEmail("admin@test.com") == null)
                Insert("admin@test.com", "Sistem Yöneticisi", HashPassword("Admin123!"), "Admin");

            if (GetByEmail("user@test.com") == null)
                Insert("user@test.com", "Test Kullanıcı", HashPassword("User123!"), "User");
        }

        public AuthUser? GetByEmail(string email)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT Id, Email, FullName, PasswordHash, Role FROM AuthUsers WHERE Email = @Email", conn);
            cmd.Parameters.AddWithValue("@Email", email);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new AuthUser
                {
                    Id = reader.GetInt32(0),
                    Email = reader.GetString(1),
                    FullName = reader.GetString(2),
                    PasswordHash = reader.GetString(3),
                    Role = reader.GetString(4)
                };
            }
            return null;
        }

        public (bool Success, string Message) Register(string email, string fullName, string password, string role = "User")
        {
            if (GetByEmail(email) != null) return (false, "Bu email zaten kayıtlı");
            Insert(email, fullName, HashPassword(password), role);
            return (true, "Kayıt başarılı");
        }

        public bool ChangePassword(string email, string newPassword)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("UPDATE AuthUsers SET PasswordHash = @Hash WHERE Email = @Email", conn);
            cmd.Parameters.AddWithValue("@Hash", HashPassword(newPassword));
            cmd.Parameters.AddWithValue("@Email", email);
            return cmd.ExecuteNonQuery() > 0;
        }

        private void Insert(string email, string fullName, string passwordHash, string role)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "INSERT INTO AuthUsers (Email, FullName, PasswordHash, Role) VALUES (@Email, @FullName, @PasswordHash, @Role)",
                conn);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@FullName", fullName);
            cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
            cmd.Parameters.AddWithValue("@Role", role);
            cmd.ExecuteNonQuery();
        }

        public bool VerifyPassword(AuthUser user, string password)
            => user.PasswordHash == HashPassword(password);

        public static string HashPassword(string password)
        {
            var bytes = Encoding.UTF8.GetBytes(password + "RazorProjSalt_v1");
            var hash = SHA256.HashData(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
