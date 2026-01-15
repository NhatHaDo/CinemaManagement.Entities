using Microsoft.EntityFrameworkCore.Storage;
using CinemaManagement.Entities;
using CinemaManagement.DAL.Repositories;
using System;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.UnitOfWork
{

    public class UnitOfWork : IUnitOfWork
    {
        private readonly CinemaDbContext _context;
        private IDbContextTransaction _transaction;

        // Lazy initialization - chỉ tạo khi cần dùng
        private IMovieRepository _movies;
        private IRoomRepository _rooms;
        private ISeatRepository _seats;
        private IShowtimeRepository _showtimes;
        private ITicketRepository _tickets;
        private IUserRepository _users;
        private IRoleRepository _roles;
        public ITicketDetailRepository TicketDetails { get; }

        public UnitOfWork(CinemaDbContext context)
        {
            _context = context;

            TicketDetails = new TicketDetailRepository(_context);
        }

        // Repositories Properties với Lazy Loading
        public IMovieRepository Movies
        {
            get { return _movies ??= new MovieRepository(_context); }
        }

        public IRoomRepository Rooms
        {
            get { return _rooms ??= new RoomRepository(_context); }
        }

        public ISeatRepository Seats
        {
            get { return _seats ??= new SeatRepository(_context); }
        }

        public IShowtimeRepository Showtimes
        {
            get { return _showtimes ??= new ShowtimeRepository(_context); }
        }

        public ITicketRepository Tickets
        {
            get { return _tickets ??= new TicketRepository(_context); }
        }

        public IUserRepository Users
        {
            get { return _users ??= new UserRepository(_context); }
        }

        public IRoleRepository Roles
        {
            get { return _roles ??= new RoleRepository(_context); }
        }

        // SaveChanges method
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        // Transaction methods
        public async Task BeginTransactionAsync()
        {
            if (_transaction != null)
            {
                throw new InvalidOperationException("Transaction đã được bắt đầu");
            }
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction == null)
            {
                throw new InvalidOperationException("Không có transaction nào để commit");
            }

            try
            {
                await _context.SaveChangesAsync();
                await _transaction.CommitAsync();
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        // Dispose method
        public void Dispose()
        {
            _transaction?.Dispose();
            _context?.Dispose();
        }
    }
}