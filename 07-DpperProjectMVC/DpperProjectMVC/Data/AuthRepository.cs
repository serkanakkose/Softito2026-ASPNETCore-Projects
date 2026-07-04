using System.Data;
using System.Security.Cryptography;
using System.Text;
using Dapper;
using DpperProjectMVC.Models;
using Microsoft.Data.SqlClient;

namespace DpperProjectMVC.Data
{
    // Dapper + stored procedure ile kimlik doğrulama katmanı
    public class AuthRepository
    {
        private readonly string _connectionString;

        public AuthRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Idempotent kurulum: tablo + stored proc'ları oluşturur, test kullanıcılarını seed'ler
        public void EnsureSchemaAndSeed()
        {
            using var db = new SqlConnection(_connectionString);
            db.Open();

            // Tablo
            db.Execute(@"
                IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AuthUsers')
                BEGIN
                    CREATE TABLE AuthUsers (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        Email NVARCHAR(200) NOT NULL UNIQUE,
                        FullName NVARCHAR(200) NOT NULL,
                        PasswordHash NVARCHAR(500) NOT NULL,
                        Role NVARCHAR(50) NOT NULL DEFAULT 'User'
                    );
                END");

            // Login SP
            db.Execute(@"
                IF OBJECT_ID('sp_Auth_GetByEmail', 'P') IS NOT NULL
                    DROP PROCEDURE sp_Auth_GetByEmail;");
            db.Execute(@"
                CREATE PROCEDURE sp_Auth_GetByEmail
                    @Email NVARCHAR(200)
                AS
                BEGIN
                    SELECT Id, Email, FullName, PasswordHash, Role
                    FROM AuthUsers
                    WHERE Email = @Email;
                END");

            // Register SP
            db.Execute(@"
                IF OBJECT_ID('sp_Auth_Register', 'P') IS NOT NULL
                    DROP PROCEDURE sp_Auth_Register;");
            db.Execute(@"
                CREATE PROCEDURE sp_Auth_Register
                    @Email NVARCHAR(200),
                    @FullName NVARCHAR(200),
                    @PasswordHash NVARCHAR(500),
                    @Role NVARCHAR(50) = 'User'
                AS
                BEGIN
                    IF EXISTS (SELECT 1 FROM AuthUsers WHERE Email = @Email)
                    BEGIN
                        SELECT CAST(0 AS INT) AS Success, 'Bu email zaten kayıtlı' AS Message;
                        RETURN;
                    END
                    INSERT INTO AuthUsers (Email, FullName, PasswordHash, Role)
                    VALUES (@Email, @FullName, @PasswordHash, @Role);
                    SELECT CAST(1 AS INT) AS Success, 'Kayıt başarılı' AS Message;
                END");

            // ChangePassword SP
            db.Execute(@"
                IF OBJECT_ID('sp_Auth_ChangePassword', 'P') IS NOT NULL
                    DROP PROCEDURE sp_Auth_ChangePassword;");
            db.Execute(@"
                CREATE PROCEDURE sp_Auth_ChangePassword
                    @Email NVARCHAR(200),
                    @NewPasswordHash NVARCHAR(500)
                AS
                BEGIN
                    UPDATE AuthUsers SET PasswordHash = @NewPasswordHash WHERE Email = @Email;
                    SELECT @@ROWCOUNT AS AffectedRows;
                END");

            // Seed test kullanıcıları
            var adminExists = db.QueryFirstOrDefault<AuthUser>(
                "sp_Auth_GetByEmail",
                new { Email = "admin@test.com" },
                commandType: CommandType.StoredProcedure);
            if (adminExists == null)
            {
                db.Execute(
                    "sp_Auth_Register",
                    new
                    {
                        Email = "admin@test.com",
                        FullName = "Sistem Yöneticisi",
                        PasswordHash = HashPassword("Admin123!"),
                        Role = "Admin"
                    },
                    commandType: CommandType.StoredProcedure);
            }

            var userExists = db.QueryFirstOrDefault<AuthUser>(
                "sp_Auth_GetByEmail",
                new { Email = "user@test.com" },
                commandType: CommandType.StoredProcedure);
            if (userExists == null)
            {
                db.Execute(
                    "sp_Auth_Register",
                    new
                    {
                        Email = "user@test.com",
                        FullName = "Test Kullanıcı",
                        PasswordHash = HashPassword("User123!"),
                        Role = "User"
                    },
                    commandType: CommandType.StoredProcedure);
            }
        }

        public AuthUser? GetByEmail(string email)
        {
            using var db = new SqlConnection(_connectionString);
            db.Open();
            return db.QueryFirstOrDefault<AuthUser>(
                "sp_Auth_GetByEmail",
                new { Email = email },
                commandType: CommandType.StoredProcedure);
        }

        public (bool Success, string Message) Register(string email, string fullName, string password, string role = "User")
        {
            using var db = new SqlConnection(_connectionString);
            db.Open();
            var result = db.QueryFirstOrDefault<(int Success, string Message)>(
                "sp_Auth_Register",
                new
                {
                    Email = email,
                    FullName = fullName,
                    PasswordHash = HashPassword(password),
                    Role = role
                },
                commandType: CommandType.StoredProcedure);
            return (result.Success == 1, result.Message);
        }

        public bool ChangePassword(string email, string newPassword)
        {
            using var db = new SqlConnection(_connectionString);
            db.Open();
            var affected = db.QueryFirstOrDefault<int>(
                "sp_Auth_ChangePassword",
                new { Email = email, NewPasswordHash = HashPassword(newPassword) },
                commandType: CommandType.StoredProcedure);
            return affected > 0;
        }

        public bool VerifyPassword(AuthUser user, string password)
            => user.PasswordHash == HashPassword(password);

        // Basit SHA256 hash — production'da BCrypt/Argon2 tercih edilir
        public static string HashPassword(string password)
        {
            var bytes = Encoding.UTF8.GetBytes(password + "DpperMVCSalt_v1");
            var hash = SHA256.HashData(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
