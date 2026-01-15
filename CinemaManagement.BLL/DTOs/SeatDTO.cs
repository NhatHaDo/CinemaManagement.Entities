namespace CinemaManagement.BLL.DTOs
{
    public class SeatDTO
    {
        public int SeatID { get; set; }
        public int RoomID { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        public string SeatType { get; set; } = "Standard";// "Standard", "VIP", "Sweetbox"
        public bool IsActive { get; set; }

        // Navigation
        public string RoomName { get; set; } = string.Empty;
    }
}