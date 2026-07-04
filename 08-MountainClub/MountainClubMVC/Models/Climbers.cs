using System.ComponentModel.DataAnnotations;

namespace MountainClubMVC.Models
{
    public class Climbers
    {
        [Key]
        public int ClimberId { get; set; }

        public string FullName { get; set; }

        public int ExperienceYear { get; set; }

        public string Phone { get; set; }

        public string City { get; set; }
    }
}
