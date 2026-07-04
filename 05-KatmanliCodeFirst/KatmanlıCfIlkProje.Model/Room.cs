using System.ComponentModel.DataAnnotations;

namespace KatmanlıCfIlkProje.Model
{
    public class Room
    {
        [Key] // Primary Key olduğunu belirtir
        public int RoomId { get; set; }

        [Required]
        [StringLength(10)]
        public string RoomNumber { get; set; } // Örn: "101", "305-A"

        [Required]
        [StringLength(50)]
        public string RoomType { get; set; } // Örn: "Single", "Double", "Suite"

        [Required]
        public decimal PricePerNight { get; set; } // Gecelik konaklama ücreti

        public bool IsAvailable { get; set; } = true; // Oda şu an müsait mi?

        // İlişki: Bir odanın geçmişte veya gelecekte birden fazla rezervasyonu olabilir.
        public ICollection<Reservation> Reservations { get; set; }
    }
}