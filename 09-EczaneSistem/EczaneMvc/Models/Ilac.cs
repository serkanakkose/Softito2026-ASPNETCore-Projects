using System.ComponentModel.DataAnnotations;

namespace EczaneMvc.Models
{
    public class Ilac
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "İlaç adı zorunludur")]
        [Display(Name = "İlaç Adı")]
        public string? Ad { get; set; }

        [Display(Name = "Barkod")]
        public string? Barkod { get; set; }

        [Display(Name = "Fiyat (₺)")]
        public decimal Fiyat { get; set; }

        [Display(Name = "Stok Adedi")]
        public int StokAdedi { get; set; }

        [Display(Name = "Reçeteli mi?")]
        public bool ReceteliMi { get; set; }

        [Display(Name = "Kategori")]
        public int KategoriId { get; set; }

        [Display(Name = "Üretici")]
        public int UreticiId { get; set; }

        public string? KategoriAd { get; set; }
        public string? UreticiAd { get; set; }
    }
}
