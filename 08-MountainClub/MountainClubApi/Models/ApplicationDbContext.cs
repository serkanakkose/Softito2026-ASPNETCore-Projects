using Microsoft.EntityFrameworkCore;
using MountainClubApi.Models.projectbridgeapi.Models;
using projectbridgeapi.Models;

namespace MountainClubApi.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Mountains> Mountains { get; set; }

        public DbSet<Climbers> Climbers { get; set; }

        public DbSet<Expeditions> Expeditions { get; set; }

        public DbSet<Equipments> Equipments { get; set; }
    }
}
