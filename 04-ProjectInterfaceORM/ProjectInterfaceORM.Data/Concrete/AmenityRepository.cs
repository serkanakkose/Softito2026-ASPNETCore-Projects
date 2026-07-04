using ProjectInterfaceORM.Data.Abstract;
using ProjectInterfaceORM.Data.Context;
using ProjectInterfaceORM.Models.Admin;

namespace ProjectInterfaceORM.Data.Concrete
{
    public class AmenityRepository : Repository<Amenity>, IAmenityRepository
    {
        public AmenityRepository(AppDbContext context) : base(context)
        {
        }
    }
}