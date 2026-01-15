using CinemaManagement.Entities;
using CinemaManagement.Entities.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.Repositories
{
    public class TicketDetailRepository : Repository<TicketDetail>, ITicketDetailRepository
    {
        public TicketDetailRepository(CinemaDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<TicketDetail>> GetByTicketIdAsync(int ticketId)
        {
            return await _dbSet
                .Where(td => td.TicketID == ticketId)
                .Include(td => td.Seat)
                .ToListAsync();
        }

        public async Task<IEnumerable<TicketDetail>> GetByShowtimeIdAsync(int showtimeId)
        {
            return await _dbSet
                .Include(td => td.Ticket)
                .Where(td => td.Ticket.ShowtimeID == showtimeId)
                .ToListAsync();
        }
    }
}