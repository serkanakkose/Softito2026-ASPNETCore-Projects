using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectCodeFirst.Models;

public class Artwork
{
    public int ArtworkId { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = null!;

    public int? Year { get; set; }

    [StringLength(60)]
    public string? Medium { get; set; }

    [Column(TypeName = "decimal(12,2)")]
    public decimal EstimatedPrice { get; set; }

    [StringLength(300)]
    public string? ImageUrl { get; set; }

    public int ArtistId { get; set; }
    public int CategoryId { get; set; }

    public virtual Artist Artist { get; set; } = null!;
    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
