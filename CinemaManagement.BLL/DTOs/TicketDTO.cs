using System;
using System.Collections.Generic;

namespace CinemaManagement.BLL.DTOs
{
    public class TicketDTO
    {
        public int TicketID { get; set; }
        public int ShowtimeID { get; set; }
        public string CustomerName { get; set; }
        public string PhoneNumber { get; set; }      
        public string Email { get; set; }            
        public string CustomerPhone { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime BookingDate { get; set; }
        public int? UserID { get; set; }
        public string Status { get; set; }

        // Thông tin bổ sung
        public string MovieName { get; set; }
        public DateTime ShowDate { get; set; }
        public TimeSpan ShowTime { get; set; }
        public string RoomName { get; set; }
        public List<SeatInfoDTO> Seats { get; set; }

        // Display properties
        public string TotalAmountDisplay => $"{TotalAmount:N0} VNĐ";
        public string BookingDateDisplay => BookingDate.ToString("dd/MM/yyyy HH:mm");
    }

    public class SeatInfoDTO
    {
        public int SeatID { get; set; }
        public string SeatRow { get; set; }
        public int SeatNumber { get; set; }
        public string SeatType { get; set; }
        public decimal Price { get; set; }

        public string SeatDisplay => $"{SeatRow}{SeatNumber}";
    }
}