using System.Collections.Generic;
using ProjectInterfaceORM.Models.User;

namespace ProjectInterfaceORM.Models.Admin
{
    public class WorkspaceRoom
    {
        public int Id { get; set; }
        public int BranchId { get; set; } // Combobox için FK
        public string RoomName { get; set; }
        public int Capacity { get; set; }
        public decimal PricePerHour { get; set; }
        public string ImageUrl { get; set; } // Resim dosya yolu

        // İlişkiler
        public virtual Branch Branch { get; set; }
        public virtual ICollection<Reservation> Reservations { get; set; } = new HashSet<Reservation>();
        public virtual ICollection<RoomAmenity> RoomAmenities { get; set; } = new HashSet<RoomAmenity>();
    }
}