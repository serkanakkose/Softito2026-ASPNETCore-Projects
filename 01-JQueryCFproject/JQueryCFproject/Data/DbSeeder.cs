using JQueryCFproject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace JQueryCFproject.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var db = services.GetRequiredService<AppDbContext>();

            await db.Database.MigrateAsync();

            // Roller
            foreach (var role in new[] { "Admin", "User" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole<int> { Name = role });
            }

            // Admin
            if (await userManager.FindByEmailAsync("admin@test.com") == null)
            {
                var admin = new AppUser { UserName = "admin@test.com", Email = "admin@test.com", FullName = "Sistem Yöneticisi", EmailConfirmed = true };
                var r = await userManager.CreateAsync(admin, "Admin123!");
                if (r.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");
            }

            // Test User
            if (await userManager.FindByEmailAsync("user@test.com") == null)
            {
                var user = new AppUser { UserName = "user@test.com", Email = "user@test.com", FullName = "Test Kullanıcı", EmailConfirmed = true };
                var r = await userManager.CreateAsync(user, "User123!");
                if (r.Succeeded) await userManager.AddToRoleAsync(user, "User");
            }
        }
    }
}
