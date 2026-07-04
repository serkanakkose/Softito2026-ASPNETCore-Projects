using ProjectInterfaceORM.Data.Abstract;
using ProjectInterfaceORM.Data.Context;
using ProjectInterfaceORM.Models.User;

namespace ProjectInterfaceORM.Data.Concrete
{
    public class RoomAmenityRepository : Repository<RoomAmenity>, IRoomAmenityRepository
    {
        public RoomAmenityRepository(AppDbContext context) : base(context)
        {
        }
    }
}