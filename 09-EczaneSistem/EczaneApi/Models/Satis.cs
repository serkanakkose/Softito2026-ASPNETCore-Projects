namespace EczaneApi.Models
{
    public class Satis
    {
        public int Id { get; set; }
        public int IlacId { get; set; }
        public int MusteriId { get; set; }
        public int Adet { get; set; }
        public decimal ToplamTutar { get; set; }
        public DateTime SatisTarihi { get; set; }

        // JOIN'lerden gelen alanlar
        public string? IlacAd { get; set; }
        public string? MusteriAd { get; set; }
    }
}
