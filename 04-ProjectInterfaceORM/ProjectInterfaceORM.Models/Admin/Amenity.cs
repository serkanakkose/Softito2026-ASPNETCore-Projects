using System.Collections.Generic;
using ProjectInterfaceORM.Models.User;

namespace ProjectInterfaceORM.Models.Admin
{
    public class Amenity
    {
        public int Id { get; set; }
        public string Name { get; set; } // Örn: Fiber İnternet, Projeksiyon
        public string IconCss { get; set; } // FontAwesome ikonu için (Örn: "fa-wifi")

        // İlişkiler
        public virtual ICollection<RoomAmenity> RoomAmenities { get; set; } = new HashSet<RoomAmenity>();
    }
}