using Microsoft.EntityFrameworkCore;
using CinemaManagement.Entities;
using CinemaManagement.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.Repositories
{
    public class ShowtimeRepository : Repository<Showtime>, IShowtimeRepository
    {
        public ShowtimeRepository(CinemaDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Showtime>> GetShowtimesByDateAsync(DateTime date)
        {
            return await _dbSet
                .Include(s => s.Movie)
                .Include(s => s.Room)
                .Where(s => s.ShowDate.Date == date.Date && s.Status == "Available")
                .OrderBy(s => s.ShowTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<Showtime>> GetShowtimesByMovieAsync(int movieId)
        {
            return await _dbSet
                .Include(s => s.Room)
                .Where(s => s.MovieID == movieId && s.Status == "Available")
                .OrderBy(s => s.ShowDate)
                .ThenBy(s => s.ShowTime)
                .ToListAsync();
        }

        public async Task<Showtime> GetShowtimeWithDetailsAsync(int showtimeId)
        {
            return await _dbSet
                .Include(s => s.Movie)
                .Include(s => s.Room)
                    .ThenInclude(r => r.Seats)
                .FirstOrDefaultAsync(s => s.ShowtimeID == showtimeId);
        }
    }
}