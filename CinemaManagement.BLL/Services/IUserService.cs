using CinemaManagement.BLL.DTOs;
using System.Threading.Tasks;

namespace CinemaManagement.BLL.Services
{
    public interface IUserService
    {
        Task<LoginResultDTO> LoginAsync(LoginDTO loginDto);
        Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword);
        Task<bool> CreateUserAsync(UserDTO userDto, string password);
        Task<UserDTO> GetUserByIdAsync(int userId);
    }
}