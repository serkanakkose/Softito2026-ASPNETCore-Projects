namespace RazorProject.Models
{
    public class Muayene
    {
        public int Id { get; set; }
        public int HayvanId { get; set; }
        public DateTime MuayeneTarihi { get; set; }
        public string Sikayet { get; set; }
        public string Tedavi { get; set; }
    }
}
