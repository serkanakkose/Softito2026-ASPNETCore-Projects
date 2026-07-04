using System.ComponentModel.DataAnnotations;

namespace EczaneMvc.Models
{
    public class Kategori
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur")]
        [Display(Name = "Kategori Adı")]
        public string? Ad { get; set; }

        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }
    }
}
