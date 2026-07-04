using ProjectInterfaceORM.Models.Admin;

namespace ProjectInterfaceORM.Models.User
{
    public class RoomAmenity
    {
        public int WorkspaceRoomId { get; set; }
        public virtual WorkspaceRoom WorkspaceRoom { get; set; }

        public int AmenityId { get; set; }
        public virtual Amenity Amenity { get; set; }
    }
}