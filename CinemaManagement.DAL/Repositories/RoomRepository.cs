using Microsoft.EntityFrameworkCore;
using CinemaManagement.Entities;
using CinemaManagement.Entities.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.Repositories
{
    public class RoomRepository : Repository<Room>, IRoomRepository
    {
        public RoomRepository(CinemaDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Room>> GetActiveRoomsAsync()
        {
            return await _dbSet
                .Where(r => r.IsActive)
                .OrderBy(r => r.RoomName)
                .ToListAsync();
        }

        public async Task<Room> GetRoomWithSeatsAsync(int roomId)
        {
            return await _dbSet
                .Include(r => r.Seats)
                .FirstOrDefaultAsync(r => r.RoomID == roomId);
        }
    }
}