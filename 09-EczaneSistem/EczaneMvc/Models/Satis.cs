using System.ComponentModel.DataAnnotations;

namespace EczaneMvc.Models
{
    public class Satis
    {
        public int Id { get; set; }

        [Display(Name = "İlaç")]
        public int IlacId { get; set; }

        [Display(Name = "Müşteri")]
        public int MusteriId { get; set; }

        [Display(Name = "Adet")]
        public int Adet { get; set; }

        [Display(Name = "Toplam Tutar (₺)")]
        public decimal ToplamTutar { get; set; }

        [Display(Name = "Satış Tarihi")]
        [DataType(DataType.DateTime)]
        public DateTime SatisTarihi { get; set; }

        public string? IlacAd { get; set; }
        public string? MusteriAd { get; set; }
    }
}
