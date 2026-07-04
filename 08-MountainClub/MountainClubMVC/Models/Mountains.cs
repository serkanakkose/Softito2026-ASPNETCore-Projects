using System.ComponentModel.DataAnnotations;

namespace MountainClubMVC.Models
{
    public class Mountains
    {
        [Key]
        public int MountainId { get; set; }

        public string MountainName { get; set; }

        public string Country { get; set; }

        public int Height { get; set; }

        public string DifficultyLevel { get; set; }
    }
}
