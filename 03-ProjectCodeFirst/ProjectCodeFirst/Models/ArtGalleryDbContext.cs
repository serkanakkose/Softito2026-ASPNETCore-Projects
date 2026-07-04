using Microsoft.EntityFrameworkCore;

namespace ProjectCodeFirst.Models;

public class ArtGalleryDbContext : DbContext
{
    public ArtGalleryDbContext(DbContextOptions<ArtGalleryDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Artist> Artists { get; set; }
    public DbSet<Artwork> Artworks { get; set; }
    public DbSet<Exhibition> Exhibitions { get; set; }
    public DbSet<Sale> Sales { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Artwork FK'leri — kategori/sanatçı silinirse eser de kalmasın engellensin
        modelBuilder.Entity<Artwork>()
            .HasOne(a => a.Artist)
            .WithMany(x => x.Artworks)
            .HasForeignKey(a => a.ArtistId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Artwork>()
            .HasOne(a => a.Category)
            .WithMany(c => c.Artworks)
            .HasForeignKey(a => a.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Exhibition>()
            .HasOne(e => e.Artist)
            .WithMany(x => x.Exhibitions)
            .HasForeignKey(e => e.ArtistId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Artwork)
            .WithMany(w => w.Sales)
            .HasForeignKey(s => s.ArtworkId)
            .OnDelete(DeleteBehavior.Cascade);

        base.OnModelCreating(modelBuilder);
    }
}
