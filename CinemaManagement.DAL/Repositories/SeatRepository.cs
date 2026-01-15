using Microsoft.EntityFrameworkCore;
using CinemaManagement.Entities;
using CinemaManagement.Entities.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.Repositories
{
    public class SeatRepository : Repository<Seat>, ISeatRepository
    {
        public SeatRepository(CinemaDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Seat>> GetSeatsByRoomAsync(int roomId)
        {
            return await _dbSet
                .Where(s => s.RoomID == roomId && s.IsActive)
                .OrderBy(s => s.SeatRow)
                .ThenBy(s => s.SeatNumber)
                .ToListAsync();
        }

        public async Task<Seat> GetSeatWithRoomAsync(int seatId)
        {
            return await _dbSet
                .Include(s => s.Room)
                .FirstOrDefaultAsync(s => s.SeatID == seatId);
        }
    }
}