using CinemaManagement.Entities.Models;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.Repositories
{
    public interface IRoleRepository : IRepository<Role>
    {
        Task<Role> GetByNameAsync(string roleName);
    }
}