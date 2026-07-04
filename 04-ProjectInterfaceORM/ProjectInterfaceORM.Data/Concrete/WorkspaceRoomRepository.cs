using ProjectInterfaceORM.Data.Abstract;
using ProjectInterfaceORM.Data.Context;
using ProjectInterfaceORM.Models.Admin;

namespace ProjectInterfaceORM.Data.Concrete
{
    public class WorkspaceRoomRepository : Repository<WorkspaceRoom>, IWorkspaceRoomRepository
    {
        public WorkspaceRoomRepository(AppDbContext context) : base(context)
        {
        }
    }
}