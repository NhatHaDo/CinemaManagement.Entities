using CinemaManagement.BLL.DTOs;
using CinemaManagement.DAL.UnitOfWork;
using CinemaManagement.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CinemaManagement.BLL.Services
{
    public class TicketService : ITicketService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TicketService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<TicketDTO>> GetAllTicketsAsync()
        {
            var tickets = await _unitOfWork.Tickets.GetAllAsync();
            return tickets.Select(t => MapToDTO(t));
        }

        public async Task<TicketDTO> GetTicketByIdAsync(int id)
        {
            var ticket = await _unitOfWork.Tickets.GetByIdAsync(id);
            return ticket != null ? MapToDTO(ticket) : null;
        }

        public async Task<IEnumerable<TicketDTO>> GetTicketsByShowtimeAsync(int showtimeId)
        {
            try
            {
                var tickets = await _unitOfWork.Tickets.GetAllAsync();
                var filtered = tickets.Where(t => t.ShowtimeID == showtimeId).ToList();
                return filtered.Select(t => MapToDTO(t));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting tickets by showtime: {ex.Message}");
                return new List<TicketDTO>();
            }
        }

        public async Task<bool> CreateTicketAsync(TicketDTO ticketDto, List<int> seatIds)
        {
            try
            {
                if (seatIds == null || seatIds.Count == 0)
                    throw new ArgumentException("Phải chọn ít nhất 1 ghế!");

                // Tạo ticket
                var ticket = MapToEntity(ticketDto);
                ticket.BookingDate = DateTime.Now;
                ticket.Status = "Confirmed";

                await _unitOfWork.Tickets.AddAsync(ticket);
                await _unitOfWork.SaveChangesAsync();

                // Lấy thông tin suất chiếu để tính giá
                var showtime = await _unitOfWork.Showtimes.GetByIdAsync(ticketDto.ShowtimeID);
                if (showtime == null)
                    throw new Exception("Không tìm thấy suất chiếu!");

                // Lưu chi tiết ghế
                foreach (var seatId in seatIds)
                {
                    var seat = await _unitOfWork.Seats.GetByIdAsync(seatId);
                    if (seat == null)
                        continue;

                    // Tính giá theo loại ghế
                    decimal seatPrice = showtime.Price;
                    if (seat.SeatType == "VIP" || seat.SeatType == "Vip")
                        seatPrice = showtime.Price * 1.5m;
                    else if (seat.SeatType == "Sweetbox")
                        seatPrice = showtime.Price * 2m;

                    // GHÉP SeatRow + SeatNumber thành chuỗi "A1", "B2"...
                    string seatNumberStr = seat.SeatRow + seat.SeatNumber.ToString();

                    var ticketDetail = new TicketDetail
                    {
                        TicketID = ticket.TicketID,
                        SeatID = seatId,
                        SeatNumber = seatNumberStr,
                        Price = seatPrice
                    };

                    await _unitOfWork.TicketDetails.AddAsync(ticketDetail);
                }

                await _unitOfWork.SaveChangesAsync();

                // Cập nhật trạng thái suất chiếu nếu hết ghế
                await UpdateShowtimeStatusAsync(ticketDto.ShowtimeID);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating ticket: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> CancelTicketAsync(int id)
        {
            try
            {
                var ticket = await _unitOfWork.Tickets.GetByIdAsync(id);
                if (ticket == null)
                    return false;

                ticket.Status = "Cancelled";
                _unitOfWork.Tickets.Update(ticket);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error cancelling ticket: {ex.Message}");
                return false;
            }
        }

        public async Task<List<int>> GetBookedSeatIdsByShowtimeAsync(int showtimeId)
        {
            try
            {
                var ticketDetails = await _unitOfWork.TicketDetails.GetByShowtimeIdAsync(showtimeId);
                return ticketDetails.Select(td => td.SeatID).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting booked seats: {ex.Message}");
                return new List<int>();
            }
        }

        // Private helper methods
        private async Task UpdateShowtimeStatusAsync(int showtimeId)
        {
            try
            {
                var showtime = await _unitOfWork.Showtimes.GetByIdAsync(showtimeId);
                if (showtime == null)
                    return;

                var room = await _unitOfWork.Rooms.GetByIdAsync(showtime.RoomID);
                if (room == null)
                    return;

                // Đếm số ghế đã bán
                var soldTickets = await _unitOfWork.TicketDetails.GetByShowtimeIdAsync(showtimeId);
                int soldSeatsCount = soldTickets.Count();

                // Nếu đã bán hết ghế
                if (soldSeatsCount >= room.Capacity)
                {
                    showtime.Status = "Full";
                    _unitOfWork.Showtimes.Update(showtime);
                    await _unitOfWork.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating showtime status: {ex.Message}");
            }
        }

        private TicketDTO MapToDTO(Ticket ticket)
        {
            return new TicketDTO
            {
                TicketID = ticket.TicketID,
                ShowtimeID = ticket.ShowtimeID,
                CustomerName = ticket.CustomerName,
                PhoneNumber = ticket.PhoneNumber ?? string.Empty,
                Email = ticket.Email ?? string.Empty,
                TotalAmount = ticket.TotalAmount,
                BookingDate = ticket.BookingDate,
                Status = ticket.Status,

                // Navigation properties
                MovieName = ticket.Showtime?.Movie?.MovieName ?? "N/A",
                RoomName = ticket.Showtime?.Room?.RoomName ?? "N/A",
                ShowDate = ticket.Showtime?.ShowDate ?? DateTime.MinValue,
                ShowTime = ticket.Showtime?.ShowTime ?? TimeSpan.Zero
            };
        }
        public async Task<IEnumerable<TicketDTO>> GetTicketsByDateRangeAsync(
            DateTime startDate,
            DateTime endDate)
        {
            try
            {
                var tickets = await _unitOfWork.Tickets.GetAllAsync();

                var filtered = tickets
                    .Where(t => t.BookingDate >= startDate && t.BookingDate <= endDate)
                    .ToList();

                return filtered.Select(t => MapToDTO(t));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting tickets by date range: {ex.Message}");
                return new List<TicketDTO>();
            }
        }
        private Ticket MapToEntity(TicketDTO dto)
        {
            return new Ticket
            {
                TicketID = dto.TicketID,
                ShowtimeID = dto.ShowtimeID,
                CustomerName = dto.CustomerName,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                TotalAmount = dto.TotalAmount,
                BookingDate = dto.BookingDate,
                Status = dto.Status
            };
        }
    }
}