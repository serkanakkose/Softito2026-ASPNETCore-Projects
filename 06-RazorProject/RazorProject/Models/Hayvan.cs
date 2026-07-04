namespace RazorProject.Models
{
    public class Hayvan
    {
        public int Id { get; set; }
        public int SahipId { get; set; }
        public string HayvanAdi { get; set; }
        public string Tur { get; set; }
        public string Cins { get; set; }
        public int Yas { get; set; }
    }
}
