using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectCodeFirst.Models;

public class Sale
{
    public int SaleId { get; set; }

    public int ArtworkId { get; set; }

    [Required, StringLength(120)]
    public string BuyerName { get; set; } = null!;

    [Column(TypeName = "decimal(12,2)")]
    public decimal SalePrice { get; set; }

    [DataType(DataType.Date)]
    public DateOnly SaleDate { get; set; }

    public virtual Artwork Artwork { get; set; } = null!;
}
