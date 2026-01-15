using Microsoft.EntityFrameworkCore;
using CinemaManagement.Entities;
using CinemaManagement.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.Repositories
{
    public class TicketRepository : Repository<Ticket>, ITicketRepository
    {
        public TicketRepository(CinemaDbContext context) : base(context)
        {
        }

        public override async Task<IEnumerable<Ticket>> GetAllAsync()
        {
            return await _dbSet
                .Include(t => t.TicketDetails)  
                .Include(t => t.Showtime)
                    .ThenInclude(s => s.Movie)
                .Include(t => t.Showtime)
                    .ThenInclude(s => s.Room)
                .ToListAsync();
        }

        public async Task<List<int>> GetBookedSeatsByShowtimeAsync(int showtimeId)
        {
            return await _context.TicketDetails
                .Where(td => td.Ticket.ShowtimeID == showtimeId && td.Ticket.Status == "Paid")
                .Select(td => td.SeatID)
                .ToListAsync();
        }

        public async Task<bool> IsSeatAvailableAsync(int showtimeId, int seatId)
        {
            var bookedSeats = await GetBookedSeatsByShowtimeAsync(showtimeId);
            return !bookedSeats.Contains(seatId);
        }

        public async Task<Ticket> GetTicketWithDetailsAsync(int ticketId)
        {
            return await _dbSet
                .Include(t => t.Showtime)
                    .ThenInclude(s => s.Movie)
                .Include(t => t.Showtime)
                    .ThenInclude(s => s.Room)
                .Include(t => t.TicketDetails)
                    .ThenInclude(td => td.Seat)
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TicketID == ticketId);
        }

        public async Task<IEnumerable<Ticket>> GetTicketsByShowtimeAsync(int showtimeId)
        {
            return await _dbSet
                .Include(t => t.TicketDetails)
                    .ThenInclude(td => td.Seat)
                .Where(t => t.ShowtimeID == showtimeId && t.Status == "Paid")
                .OrderByDescending(t => t.BookingDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Ticket>> GetTicketsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Include(t => t.Showtime)
                    .ThenInclude(s => s.Movie)
                .Include(t => t.TicketDetails)  
                .Where(t => t.BookingDate >= startDate &&
                           t.BookingDate <= endDate &&
                           t.Status == "Paid")
                .OrderByDescending(t => t.BookingDate)
                .ToListAsync();
        }

        public async Task AddTicketDetailAsync(TicketDetail ticketDetail)
        {
            await _context.TicketDetails.AddAsync(ticketDetail);
        }

        public async Task<Dictionary<int, decimal>> GetRevenueByMovieAsync(DateTime startDate, DateTime endDate)
        {
            var result = await _dbSet
                .Where(t => t.BookingDate >= startDate &&
                           t.BookingDate <= endDate &&
                           t.Status == "Paid")
                .Include(t => t.Showtime)
                .GroupBy(t => t.Showtime.MovieID)
                .Select(g => new
                {
                    MovieID = g.Key,
                    TotalRevenue = g.Sum(t => t.TotalAmount)
                })
                .ToListAsync();

            return result.ToDictionary(x => x.MovieID, x => x.TotalRevenue);
        }

        public async Task<Dictionary<int, int>> GetTicketCountByMovieAsync(DateTime startDate, DateTime endDate)
        {
            var result = await _dbSet
                .Where(t => t.BookingDate >= startDate &&
                           t.BookingDate <= endDate &&
                           t.Status == "Paid")
                .Include(t => t.Showtime)
                .GroupBy(t => t.Showtime.MovieID)
                .Select(g => new
                {
                    MovieID = g.Key,
                    TicketCount = g.Count()
                })
                .ToListAsync();

            return result.ToDictionary(x => x.MovieID, x => x.TicketCount);
        }
    }
}