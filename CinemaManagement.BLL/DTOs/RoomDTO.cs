namespace CinemaManagement.BLL.DTOs
{
    public class RoomDTO
    {
        public int RoomID { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public bool IsActive { get; set; }
    }
}
