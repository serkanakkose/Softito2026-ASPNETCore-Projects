using System.ComponentModel.DataAnnotations;

namespace ProjectCodeFirst.Models;

public class Category
{
    public int CategoryId { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = null!;

    [StringLength(300)]
    public string? Description { get; set; }

    public virtual ICollection<Artwork> Artworks { get; set; } = new List<Artwork>();
}
