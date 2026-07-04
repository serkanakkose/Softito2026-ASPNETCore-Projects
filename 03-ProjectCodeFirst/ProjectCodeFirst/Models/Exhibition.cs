using System.ComponentModel.DataAnnotations;

namespace ProjectCodeFirst.Models;

public class Exhibition
{
    public int ExhibitionId { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = null!;

    public int ArtistId { get; set; }

    [DataType(DataType.Date)]
    public DateOnly StartDate { get; set; }

    [DataType(DataType.Date)]
    public DateOnly EndDate { get; set; }

    [Required, StringLength(120)]
    public string VenueName { get; set; } = null!;

    [StringLength(400)]
    public string? Description { get; set; }

    public virtual Artist Artist { get; set; } = null!;
}
