using ProjectInterfaceORM.Data.Abstract;
using ProjectInterfaceORM.Data.Context;
using ProjectInterfaceORM.Models.Admin;

namespace ProjectInterfaceORM.Data.Concrete
{
    public class BranchRepository : Repository<Branch>, IBranchRepository
    {
        public BranchRepository(AppDbContext context) : base(context)
        {
        }
    }
}