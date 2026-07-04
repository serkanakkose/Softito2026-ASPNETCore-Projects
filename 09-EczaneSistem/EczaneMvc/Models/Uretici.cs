using System.ComponentModel.DataAnnotations;

namespace EczaneMvc.Models
{
    public class Uretici
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Üretici adı zorunludur")]
        [Display(Name = "Üretici Adı")]
        public string? Ad { get; set; }

        [Display(Name = "Ülke")]
        public string? Ulke { get; set; }

        [Display(Name = "Telefon")]
        public string? Telefon { get; set; }
    }
}
