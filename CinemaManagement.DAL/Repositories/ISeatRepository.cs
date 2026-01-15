using CinemaManagement.Entities.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.Repositories
{
    public interface ISeatRepository : IRepository<Seat>
    {
        Task<IEnumerable<Seat>> GetSeatsByRoomAsync(int roomId);
        Task<Seat> GetSeatWithRoomAsync(int seatId);
    }
}