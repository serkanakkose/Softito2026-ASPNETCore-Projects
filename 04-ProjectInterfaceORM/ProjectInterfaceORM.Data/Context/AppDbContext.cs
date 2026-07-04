using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjectInterfaceORM.Models.Admin;
using ProjectInterfaceORM.Models.User;

namespace ProjectInterfaceORM.Data.Context
{
    public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<int>, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Branch> Branches { get; set; }
        public DbSet<WorkspaceRoom> WorkspaceRooms { get; set; }
        public DbSet<Amenity> Amenities { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<RoomAmenity> RoomAmenities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RoomAmenity>()
                .HasKey(ra => new { ra.WorkspaceRoomId, ra.AmenityId });

            modelBuilder.Entity<WorkspaceRoom>()
                .Property(w => w.PricePerHour)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<AppUser>()
                .Property(u => u.WalletBalance)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Reservation>()
                .Property(r => r.TotalPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.AppUser)
                .WithMany(u => u.Reservations)
                .HasForeignKey(r => r.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.WorkspaceRoom)
                .WithMany(w => w.Reservations)
                .HasForeignKey(r => r.WorkspaceRoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RoomAmenity>()
                .HasOne(ra => ra.WorkspaceRoom)
                .WithMany(w => w.RoomAmenities)
                .HasForeignKey(ra => ra.WorkspaceRoomId);

            modelBuilder.Entity<RoomAmenity>()
                .HasOne(ra => ra.Amenity)
                .WithMany(a => a.RoomAmenities)
                .HasForeignKey(ra => ra.AmenityId);

            modelBuilder.Entity<WorkspaceRoom>()
                .HasOne(w => w.Branch)
                .WithMany(b => b.WorkspaceRooms)
                .HasForeignKey(w => w.BranchId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
