namespace CinemaManagement.BLL.DTOs
{
    public class UserDTO
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
    }

    public class LoginDTO
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class LoginResultDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public UserDTO User { get; set; }
    }
}