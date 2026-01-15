using CinemaManagement.Entities.Models;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetByUsernameAsync(string username);
        Task<User> GetUserWithRoleAsync(int userId);
        Task<bool> IsUsernameExistsAsync(string username);
    }
}