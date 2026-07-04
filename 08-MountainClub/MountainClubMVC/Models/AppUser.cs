using Microsoft.AspNetCore.Identity;

namespace MountainClubMVC.Models;

public class AppUser : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;
}
