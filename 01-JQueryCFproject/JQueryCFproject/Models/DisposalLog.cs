namespace JQueryCFproject.Models
{
    public class DisposalLog
    {
        public int Id { get; set; }
        public string MemberName { get; set; } = string.Empty; // Atığı getiren üye
        public string WasteType { get; set; } = string.Empty;   // Atık türü
        public double Weight { get; set; }                     // Kaç kg atık getirdi?
        public string CenterName { get; set; } = string.Empty; // Hangi merkeze bıraktı?
        public DateTime DisposalDate { get; set; } = DateTime.Now; // Kayıt tarihi
    }
}
