namespace EczaneApi.Models
{
    public class Ilac
    {
        public int Id { get; set; }
        public string? Ad { get; set; }
        public string? Barkod { get; set; }
        public decimal Fiyat { get; set; }
        public int StokAdedi { get; set; }
        public bool ReceteliMi { get; set; }
        public int KategoriId { get; set; }
        public int UreticiId { get; set; }

        // JOIN'lerden gelen alanlar
        public string? KategoriAd { get; set; }
        public string? UreticiAd { get; set; }
    }
}
