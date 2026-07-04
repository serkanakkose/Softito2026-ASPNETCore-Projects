namespace MountainClubApi.Models
{
    using System.ComponentModel.DataAnnotations;

    namespace projectbridgeapi.Models
    {
        public class Expeditions
        {
            [Key]
            public int ExpeditionId { get; set; }

            public string ExpeditionName { get; set; }

            public DateTime ExpeditionDate { get; set; }

            public string Region { get; set; }

            public int ParticipantCount { get; set; }
        }
    }
}
