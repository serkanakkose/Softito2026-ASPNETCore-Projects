using ProjectInterfaceORM.Data.Abstract;
using ProjectInterfaceORM.Data.Context;
using System.Threading.Tasks;

namespace ProjectInterfaceORM.Data.Concrete
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        private IBranchRepository _branchRepository;
        private IWorkspaceRoomRepository _workspaceRoomRepository;
        private IAmenityRepository _amenityRepository;
        private IAppUserRepository _appUserRepository;
        private IReservationRepository _reservationRepository;
        private IRoomAmenityRepository _roomAmenityRepository;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IBranchRepository Branches => _branchRepository ??= new BranchRepository(_context);
        public IWorkspaceRoomRepository WorkspaceRooms => _workspaceRoomRepository ??= new WorkspaceRoomRepository(_context);
        public IAmenityRepository Amenities => _amenityRepository ??= new AmenityRepository(_context);
        public IAppUserRepository AppUsers => _appUserRepository ??= new AppUserRepository(_context);
        public IReservationRepository Reservations => _reservationRepository ??= new ReservationRepository(_context);
        public IRoomAmenityRepository RoomAmenities => _roomAmenityRepository ??= new RoomAmenityRepository(_context);

        public async Task<int> CommitAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}