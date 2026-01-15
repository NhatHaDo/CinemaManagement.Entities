using Microsoft.EntityFrameworkCore;
using CinemaManagement.Entities;
using CinemaManagement.Entities.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CinemaManagement.DAL.Repositories
{
    public class MovieRepository : Repository<Movie>, IMovieRepository
    {
        public MovieRepository(CinemaDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Movie>> GetActiveMoviesAsync()
        {
            return await _dbSet
                .Where(m => m.IsActive)
                .OrderByDescending(m => m.ReleaseDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> SearchByNameAsync(string movieName)
        {
            if (string.IsNullOrWhiteSpace(movieName))
                return await GetActiveMoviesAsync();

            return await _dbSet
                .Where(m => m.MovieName.Contains(movieName) && m.IsActive)
                .OrderBy(m => m.MovieName)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(string genre)
        {
            if (string.IsNullOrWhiteSpace(genre))
                return await GetActiveMoviesAsync();

            return await _dbSet
                .Where(m => m.Genre.Contains(genre) && m.IsActive)
                .OrderByDescending(m => m.ReleaseDate)
                .ToListAsync();
        }

        public async Task<Movie> GetMovieWithShowtimesAsync(int movieId)
        {
            return await _dbSet
                .Include(m => m.Showtimes)
                    .ThenInclude(s => s.Room)
                .FirstOrDefaultAsync(m => m.MovieID == movieId);
        }

        public async Task<IEnumerable<string>> GetDistinctGenresAsync()
        {
            try
            {
                // Lấy tất cả genres từ database
                var allGenres = await _dbSet
                    .Where(m => m.IsActive && !string.IsNullOrEmpty(m.Genre))
                    .Select(m => m.Genre)
                    .ToListAsync();  // ← ToListAsync() để về client-side trước

                // Xử lý split ở client-side
                var genreSet = new HashSet<string>();

                foreach (var genreString in allGenres)
                {
                    // Split theo dấu phẩy hoặc chấm phẩy
                    var parts = genreString.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (var part in parts)
                    {
                        var trimmed = part.Trim();
                        if (!string.IsNullOrEmpty(trimmed))
                        {
                            genreSet.Add(trimmed);
                        }
                    }
                }

                return genreSet.OrderBy(g => g).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting genres: {ex.Message}");
                return new List<string>();
            }
        }
    }
}