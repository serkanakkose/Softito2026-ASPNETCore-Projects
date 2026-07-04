using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KatmanlıCfIlkProje.Model
{
    public class Reservation
    {
        [Key]
        public int ReservationId { get; set; }

        [Required]
        public DateTime CheckInDate { get; set; } // Giriş Tarihi

        [Required]
        public DateTime CheckOutDate { get; set; } // Çıkış Tarihi

        public decimal TotalPrice { get; set; } // Konaklama gün sayısı * Gecelik Ücret

        public bool IsCancelled { get; set; } = false; // Rezervasyon iptal edildi mi?


        // --- İLİŞKİLER (FOREIGN KEY TANIMLAMALARI) ---

        // Oda İlişkisi
        [Required]
        public int RoomId { get; set; } // Foreign Key

        [ForeignKey("RoomId")]
        public Room Room { get; set; } // Navigation Property


        // Müşteri İlişkisi
        [Required]
        public int CustomerId { get; set; } // Foreign Key

        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; } // Navigation Property
    }
}