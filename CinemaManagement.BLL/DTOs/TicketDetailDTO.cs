namespace CinemaManagement.BLL.DTOs
{
    public class TicketDetailDTO
    {
        public int TicketDetailID { get; set; }
        public int TicketID { get; set; }
        public int SeatID { get; set; }
        public string SeatNumber { get; set; }
        public decimal Price { get; set; }
    }
}