namespace JQueryCFproject.Models
{
    public class RecycleCenter
    {
        public int Id { get; set; }
        public string CenterName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public double DailyCapacityKg { get; set; } // Günlük maksimum atık işleme kapasitesi
    }
}
