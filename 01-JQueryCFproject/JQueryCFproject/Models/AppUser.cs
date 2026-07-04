using Microsoft.AspNetCore.Identity;

namespace JQueryCFproject.Models;

public class AppUser : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;
}
