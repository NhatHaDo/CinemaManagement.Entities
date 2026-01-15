using CinemaManagement.Entities.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.Repositories
{
    public interface ITicketDetailRepository : IRepository<TicketDetail>
    {
        Task<IEnumerable<TicketDetail>> GetByTicketIdAsync(int ticketId);
        Task<IEnumerable<TicketDetail>> GetByShowtimeIdAsync(int showtimeId);
    }
}