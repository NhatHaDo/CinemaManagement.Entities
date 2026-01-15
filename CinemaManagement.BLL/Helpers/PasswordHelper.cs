using BCrypt.Net;

namespace CinemaManagement.BLL.Helpers
{

    /// Helper để hash và verify password sử dụng BCrypt
    public static class PasswordHelper
    {
        /// Hash password sử dụng BCrypt
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /// Verify password với hash
        public static bool VerifyPassword(string password, string hash)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(password, hash);
            }
            catch
            {
                return false;
            }
        }
    }
}