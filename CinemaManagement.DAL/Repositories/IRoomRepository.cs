using CinemaManagement.Entities.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.Repositories
{
    public interface IRoomRepository : IRepository<Room>
    {
        Task<IEnumerable<Room>> GetActiveRoomsAsync();
        Task<Room> GetRoomWithSeatsAsync(int roomId);
    }
}