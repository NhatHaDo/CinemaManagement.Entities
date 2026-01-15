using System;

namespace CinemaManagement.BLL.DTOs
{
    public class ShowtimeDTO
    {
        public int ShowtimeID { get; set; }
        public int MovieID { get; set; }
        public int RoomID { get; set; }
        public DateTime ShowDate { get; set; }
        public TimeSpan ShowTime { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }

        // Thông tin bổ sung
        public string MovieName { get; set; }
        public string RoomName { get; set; }
        public int AvailableSeats { get; set; }
        public int TotalSeats { get; set; }

        // Display properties
        public string ShowDateDisplay => ShowDate.ToString("dd/MM/yyyy");
        public string ShowTimeDisplay => ShowTime.ToString(@"hh\:mm");
        public string PriceDisplay => $"{Price:N0} VNĐ";
    }
}