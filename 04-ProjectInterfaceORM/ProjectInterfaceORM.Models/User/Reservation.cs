using System;
using ProjectInterfaceORM.Models.Admin;

namespace ProjectInterfaceORM.Models.User
{
    public class Reservation
    {
        public int Id { get; set; }
        public int AppUserId { get; set; }
        public int WorkspaceRoomId { get; set; }
        public DateTime ReservationDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public decimal TotalPrice { get; set; }
        public bool IsApproved { get; set; } // Admin onayı gerekirse diye

        // İlişkiler
        public virtual AppUser AppUser { get; set; }
        public virtual WorkspaceRoom WorkspaceRoom { get; set; }
    }
}