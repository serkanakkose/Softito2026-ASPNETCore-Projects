namespace JQueryCFproject.Models
{
    public class WasteType
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Örn: Plastik, Kağıt, Pil
        public int PointPerKg { get; set; } // Kilogram başına verilecek ödül puanı
    }
}
