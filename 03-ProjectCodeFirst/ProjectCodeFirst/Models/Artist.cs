using System.ComponentModel.DataAnnotations;

namespace ProjectCodeFirst.Models;

public class Artist
{
    public int ArtistId { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = null!;

    [StringLength(50)]
    public string? Nationality { get; set; }

    public int? BirthYear { get; set; }

    [StringLength(500)]
    public string? Bio { get; set; }

    public virtual ICollection<Artwork> Artworks { get; set; } = new List<Artwork>();
    public virtual ICollection<Exhibition> Exhibitions { get; set; } = new List<Exhibition>();
}
