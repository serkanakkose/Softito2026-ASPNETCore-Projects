using System.ComponentModel.DataAnnotations;

namespace MountainClubMVC.Models
{
    public class Equipments
    {
        [Key]
        public int EquipmentId { get; set; }

        public string EquipmentName { get; set; }

        public string Brand { get; set; }

        public int StockQuantity { get; set; }

        public decimal Price { get; set; }
    }
}
