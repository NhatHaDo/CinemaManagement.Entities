using CinemaManagement.BLL.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaManagement.BLL.Services
{
    public interface ITicketService
    {
        Task<IEnumerable<TicketDTO>> GetAllTicketsAsync();
        Task<TicketDTO> GetTicketByIdAsync(int id);
        Task<IEnumerable<TicketDTO>> GetTicketsByShowtimeAsync(int showtimeId);
        Task<bool> CreateTicketAsync(TicketDTO ticketDto, List<int> seatIds);
        Task<bool> CancelTicketAsync(int id);
        Task<List<int>> GetBookedSeatIdsByShowtimeAsync(int showtimeId);
        Task<IEnumerable<TicketDTO>> GetTicketsByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}