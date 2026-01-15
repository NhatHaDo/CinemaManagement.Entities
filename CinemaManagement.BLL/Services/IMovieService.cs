using CinemaManagement.BLL.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaManagement.BLL.Services
{
    public interface IMovieService
    {
        Task<IEnumerable<MovieDTO>> GetAllMoviesAsync();
        Task<IEnumerable<MovieDTO>> GetActiveMoviesAsync();
        Task<MovieDTO> GetMovieByIdAsync(int id);
        Task<IEnumerable<MovieDTO>> SearchMoviesAsync(string keyword);
        Task<IEnumerable<MovieDTO>> GetMoviesByGenreAsync(string genre);
        Task<IEnumerable<string>> GetAllGenresAsync();

        Task<bool> AddMovieAsync(MovieDTO movieDto);
        Task<bool> UpdateMovieAsync(MovieDTO movieDto);
        Task<bool> DeleteMovieAsync(int id);
        Task<bool> RestoreMovieAsync(int id);
    }
}