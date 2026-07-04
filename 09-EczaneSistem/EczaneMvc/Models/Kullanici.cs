using System.ComponentModel.DataAnnotations;

namespace EczaneMvc.Models
{
    public class Kullanici
    {
        public int Id { get; set; }

        [Display(Name = "Ad Soyad")]
        public string? AdSoyad { get; set; }

        [Required(ErrorMessage = "Email zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir email giriniz")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur")]
        [DataType(DataType.Password)]
        public string? Sifre { get; set; }
    }
}
