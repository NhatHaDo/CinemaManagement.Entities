using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.Repositories
{
    public interface IRepository<T> where T : class
    {
        // READ Operations
        Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

        // CREATE Operations
        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);

        // UPDATE Operations
        void Update(T entity);

        // DELETE Operations
        void Delete(T entity);
        void DeleteRange(IEnumerable<T> entities);

        // UTILITY Operations
        Task<int> CountAsync(Expression<Func<T, bool>> predicate = null);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
    }
}