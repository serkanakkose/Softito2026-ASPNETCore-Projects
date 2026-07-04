using System.Collections.Generic;

namespace ProjectInterfaceORM.Models.Admin
{
    public class Branch
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }

        // İlişkiler
        public virtual ICollection<WorkspaceRoom> WorkspaceRooms { get; set; } = new HashSet<WorkspaceRoom>();
    }
}