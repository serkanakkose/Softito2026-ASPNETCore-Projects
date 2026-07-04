namespace DpperProjectMVC.Models
{
    // Kimlik doğrulama için ayrı tip (domain UserModel'den bağımsız)
    public class AuthUser
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
    }
}
