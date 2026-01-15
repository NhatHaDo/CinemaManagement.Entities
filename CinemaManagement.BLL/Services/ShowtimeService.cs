using CinemaManagement.BLL.DTOs;
using CinemaManagement.DAL.UnitOfWork;
using CinemaManagement.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CinemaManagement.BLL.Services
{
    public class ShowtimeService : IShowtimeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ShowtimeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ShowtimeDTO>> GetAllShowtimesAsync()
        {
            var showtimes = await _unitOfWork.Showtimes.GetAllAsync();
            return showtimes.Select(s => MapToDTO(s));
        }

        public async Task<ShowtimeDTO> GetShowtimeByIdAsync(int id)
        {
            var showtime = await _unitOfWork.Showtimes.GetByIdAsync(id);
            return showtime != null ? MapToDTO(showtime) : null;
        }

        public async Task<IEnumerable<ShowtimeDTO>> GetShowtimesByMovieAsync(int movieId)
        {
            var showtimes = await _unitOfWork.Showtimes.GetAllAsync();
            var filtered = showtimes.Where(s => s.MovieID == movieId).ToList();
            return filtered.Select(s => MapToDTO(s));
        }

        public async Task<IEnumerable<ShowtimeDTO>> GetShowtimesByRoomAsync(int roomId)
        {
            var showtimes = await _unitOfWork.Showtimes.GetAllAsync();
            var filtered = showtimes.Where(s => s.RoomID == roomId).ToList();
            return filtered.Select(s => MapToDTO(s));
        }

        public async Task<IEnumerable<ShowtimeDTO>> GetShowtimesByDateAsync(DateTime date)
        {
            var showtimes = await _unitOfWork.Showtimes.GetAllAsync();
            var filtered = showtimes.Where(s => s.ShowDate.Date == date.Date).ToList();
            return filtered.Select(s => MapToDTO(s));
        }

        public async Task<IEnumerable<ShowtimeDTO>> GetShowtimesByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var showtimes = await _unitOfWork.Showtimes.GetAllAsync();

                var filtered = showtimes
                    .Where(s => s.ShowDate >= fromDate.Date && s.ShowDate <= toDate.Date)
                    .OrderBy(s => s.ShowDate)
                    .ThenBy(s => s.ShowTime)
                    .ToList();

                return filtered.Select(s => MapToDTO(s));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting showtimes by date range: {ex.Message}");
                return new List<ShowtimeDTO>();
            }
        }

        public async Task<bool> AddShowtimeAsync(ShowtimeDTO showtimeDto)
        {
            try
            {
                if (showtimeDto.MovieID <= 0 || showtimeDto.RoomID <= 0)
                    throw new ArgumentException("MovieID và RoomID không hợp lệ");

                if (showtimeDto.Price <= 0)
                    throw new ArgumentException("Giá vé phải lớn hơn 0");

                // Check conflict
                var hasConflict = await CheckShowtimeConflictAsync(
                    showtimeDto.RoomID,
                    showtimeDto.ShowDate,
                    showtimeDto.ShowTime
                );

                if (hasConflict)
                    throw new Exception("Lịch chiếu bị trùng với lịch chiếu khác trong cùng phòng!");

                var showtime = MapToEntity(showtimeDto);
                showtime.CreatedDate = DateTime.Now;

                await _unitOfWork.Showtimes.AddAsync(showtime);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding showtime: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateShowtimeAsync(ShowtimeDTO showtimeDto)
        {
            try
            {
                if (showtimeDto.ShowtimeID <= 0)
                    throw new ArgumentException("ShowtimeID không hợp lệ");

                var showtime = await _unitOfWork.Showtimes.GetByIdAsync(showtimeDto.ShowtimeID);
                if (showtime == null)
                    return false;

                // Check conflict
                var hasConflict = await CheckShowtimeConflictAsync(
                    showtimeDto.RoomID,
                    showtimeDto.ShowDate,
                    showtimeDto.ShowTime,
                    showtimeDto.ShowtimeID
                );

                if (hasConflict)
                    throw new Exception("Lịch chiếu bị trùng với lịch chiếu khác!");

                showtime.MovieID = showtimeDto.MovieID;
                showtime.RoomID = showtimeDto.RoomID;
                showtime.ShowDate = showtimeDto.ShowDate;
                showtime.ShowTime = showtimeDto.ShowTime;
                showtime.Price = showtimeDto.Price;
                showtime.Status = showtimeDto.Status;

                _unitOfWork.Showtimes.Update(showtime);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating showtime: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteShowtimeAsync(int id)
        {
            try
            {
                var showtime = await _unitOfWork.Showtimes.GetByIdAsync(id);
                if (showtime == null)
                    return false;

                // Kiểm tra xem có vé đã bán chưa
                var tickets = await _unitOfWork.Tickets.GetAllAsync();
                var hasTickets = tickets.Any(t => t.ShowtimeID == id);

                if (hasTickets)
                {
                    throw new Exception("Không thể xóa lịch chiếu đã có người đặt vé!");
                }

                _unitOfWork.Showtimes.Delete(showtime);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting showtime: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> CheckShowtimeConflictAsync(
            int roomId,
            DateTime showDate,
            TimeSpan showTime,
            int? excludeShowtimeId = null)
        {
            try
            {
                var showtimes = await _unitOfWork.Showtimes.GetAllAsync();

                var conflictingShowtimes = showtimes.Where(s =>
                    s.RoomID == roomId &&
                    s.ShowDate.Date == showDate.Date &&
                    (excludeShowtimeId == null || s.ShowtimeID != excludeShowtimeId)
                ).ToList();

                foreach (var existing in conflictingShowtimes)
                {
                    // Khoảng cách tối thiểu giữa 2 suất chiếu: 30 phút
                    var timeDiff = Math.Abs((showTime - existing.ShowTime).TotalMinutes);

                    if (timeDiff < 30)
                        return true; // Có conflict
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking showtime conflict: {ex.Message}");
                return false;
            }
        }

        // Helper methods
        private ShowtimeDTO MapToDTO(Showtime showtime)
        {
            return new ShowtimeDTO
            {
                ShowtimeID = showtime.ShowtimeID,
                MovieID = showtime.MovieID,
                RoomID = showtime.RoomID,
                ShowDate = showtime.ShowDate,
                ShowTime = showtime.ShowTime,
                Price = showtime.Price,
                Status = showtime.Status ?? "Available",
                MovieName = showtime.Movie?.MovieName ?? "N/A",
                RoomName = showtime.Room?.RoomName ?? "N/A"
            };
        }

        private Showtime MapToEntity(ShowtimeDTO dto)
        {
            return new Showtime
            {
                ShowtimeID = dto.ShowtimeID,
                MovieID = dto.MovieID,
                RoomID = dto.RoomID,
                ShowDate = dto.ShowDate,
                ShowTime = dto.ShowTime,
                Price = dto.Price,
                Status = dto.Status,
                CreatedDate = DateTime.Now
            };
        }
    }
}