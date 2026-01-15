using CinemaManagement.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaManagement.BLL.Services
{
    public interface IShowtimeService
    {
        Task<IEnumerable<ShowtimeDTO>> GetAllShowtimesAsync();
        Task<ShowtimeDTO> GetShowtimeByIdAsync(int id);
        Task<IEnumerable<ShowtimeDTO>> GetShowtimesByMovieAsync(int movieId);
        Task<IEnumerable<ShowtimeDTO>> GetShowtimesByRoomAsync(int roomId);
        Task<IEnumerable<ShowtimeDTO>> GetShowtimesByDateAsync(DateTime date);
        Task<IEnumerable<ShowtimeDTO>> GetShowtimesByDateRangeAsync(DateTime fromDate, DateTime toDate);
        Task<bool> DeleteShowtimeAsync(int id);

        Task<bool> AddShowtimeAsync(ShowtimeDTO showtimeDto);
        Task<bool> UpdateShowtimeAsync(ShowtimeDTO showtimeDto);
        Task<bool> CheckShowtimeConflictAsync(int roomId, DateTime showDate, TimeSpan showTime, int? excludeShowtimeId = null);
    }
}