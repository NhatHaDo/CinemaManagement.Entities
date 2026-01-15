using CinemaManagement.Entities.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.Repositories
{
    public interface IMovieRepository : IRepository<Movie>
    {
        Task<IEnumerable<Movie>> GetActiveMoviesAsync();
        Task<IEnumerable<Movie>> SearchByNameAsync(string movieName);
        Task<IEnumerable<Movie>> GetMoviesByGenreAsync(string genre);
        Task<Movie> GetMovieWithShowtimesAsync(int movieId);
        Task<IEnumerable<string>> GetDistinctGenresAsync();
    }
}