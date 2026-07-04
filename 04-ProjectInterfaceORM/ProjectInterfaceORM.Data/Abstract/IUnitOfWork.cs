using System;
using System.Threading.Tasks;

namespace ProjectInterfaceORM.Data.Abstract
{
    public interface IUnitOfWork : IDisposable
    {
        IBranchRepository Branches { get; }
        IWorkspaceRoomRepository WorkspaceRooms { get; }
        IAmenityRepository Amenities { get; }
        IAppUserRepository AppUsers { get; }
        IReservationRepository Reservations { get; }
        IRoomAmenityRepository RoomAmenities { get; }

        Task<int> CommitAsync();
    }
}