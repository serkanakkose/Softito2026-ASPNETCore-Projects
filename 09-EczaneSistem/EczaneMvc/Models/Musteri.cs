using System.ComponentModel.DataAnnotations;

namespace EczaneMvc.Models
{
    public class Musteri
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur")]
        [Display(Name = "Ad Soyad")]
        public string? AdSoyad { get; set; }

        [Display(Name = "Telefon")]
        public string? Telefon { get; set; }

        [EmailAddress]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Display(Name = "Doğum Tarihi")]
        [DataType(DataType.Date)]
        public DateTime DogumTarihi { get; set; }
    }
}
