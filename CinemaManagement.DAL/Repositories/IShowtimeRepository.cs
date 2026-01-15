using CinemaManagement.Entities.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.Repositories
{
    public interface IShowtimeRepository : IRepository<Showtime>
    {
        Task<IEnumerable<Showtime>> GetShowtimesByDateAsync(DateTime date);
        Task<IEnumerable<Showtime>> GetShowtimesByMovieAsync(int movieId);
        Task<Showtime> GetShowtimeWithDetailsAsync(int showtimeId);
    }
}