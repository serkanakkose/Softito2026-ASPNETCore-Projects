using Microsoft.AspNetCore.Identity;

namespace KatmanlıCfIlkProje.Model;

public class AppUser : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;
}
