using ProjectInterfaceORM.Data.Abstract;
using ProjectInterfaceORM.Data.Context;
using ProjectInterfaceORM.Models.User;

namespace ProjectInterfaceORM.Data.Concrete
{
    public class AppUserRepository : Repository<AppUser>, IAppUserRepository
    {
        public AppUserRepository(AppDbContext context) : base(context)
        {
        }
    }
}