using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JQueryCFproject.Models
{
    public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<int>, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<RecycleCenter> RecycleCenters { get; set; }
        public DbSet<WasteType> WasteTypes { get; set; }
        public DbSet<DisposalLog> DisposalLogs { get; set; }
    }
}
