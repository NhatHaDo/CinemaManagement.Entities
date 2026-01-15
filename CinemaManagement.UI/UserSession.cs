using CinemaManagement.BLL.DTOs;

namespace CinemaManagement.UI
{
    public static class UserSession
    {
        public static UserDTO CurrentUser { get; set; }

        public static bool IsLoggedIn => CurrentUser != null;

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}