using CinemaManagement.DAL.Repositories;
using System;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        // Repositories Properties
        IMovieRepository Movies { get; }
        IRoomRepository Rooms { get; }
        ISeatRepository Seats { get; }
        IShowtimeRepository Showtimes { get; }
        ITicketRepository Tickets { get; }
        IUserRepository Users { get; }
        IRoleRepository Roles { get; }
        ITicketDetailRepository TicketDetails { get; }

        // SaveChanges method
        Task<int> SaveChangesAsync();

        // Transaction methods
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}