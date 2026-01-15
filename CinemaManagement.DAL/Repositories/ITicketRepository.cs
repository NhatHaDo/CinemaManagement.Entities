using CinemaManagement.Entities.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.Repositories
{
    public interface ITicketRepository : IRepository<Ticket>
    {
        // Kiểm tra ghế đã đặt
        Task<List<int>> GetBookedSeatsByShowtimeAsync(int showtimeId);
        Task<bool> IsSeatAvailableAsync(int showtimeId, int seatId);

        // Lấy thông tin vé
        Task<Ticket> GetTicketWithDetailsAsync(int ticketId);
        Task<IEnumerable<Ticket>> GetTicketsByShowtimeAsync(int showtimeId);
        Task<IEnumerable<Ticket>> GetTicketsByDateRangeAsync(DateTime startDate, DateTime endDate);

        // Thêm chi tiết vé
        Task AddTicketDetailAsync(TicketDetail ticketDetail);

        // Báo cáo
        Task<Dictionary<int, decimal>> GetRevenueByMovieAsync(DateTime startDate, DateTime endDate);
        Task<Dictionary<int, int>> GetTicketCountByMovieAsync(DateTime startDate, DateTime endDate);
    }
}