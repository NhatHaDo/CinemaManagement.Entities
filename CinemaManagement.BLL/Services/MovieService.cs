using CinemaManagement.BLL.DTOs;
using CinemaManagement.DAL.UnitOfWork;
using CinemaManagement.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CinemaManagement.BLL.Services
{
    public class MovieService : IMovieService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MovieService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<MovieDTO>> GetAllMoviesAsync()
        {
            var movies = await _unitOfWork.Movies.GetAllAsync();
            return movies.Select(m => MapToDTO(m));
        }

        public async Task<IEnumerable<MovieDTO>> GetActiveMoviesAsync()
        {
            var movies = await _unitOfWork.Movies.GetActiveMoviesAsync();
            return movies.Select(m => MapToDTO(m));
        }

        public async Task<MovieDTO> GetMovieByIdAsync(int id)
        {
            var movie = await _unitOfWork.Movies.GetByIdAsync(id);
            return movie != null ? MapToDTO(movie) : null;
        }

        public async Task<IEnumerable<MovieDTO>> SearchMoviesAsync(string keyword)
        {
            var movies = await _unitOfWork.Movies.SearchByNameAsync(keyword);
            return movies.Select(m => MapToDTO(m));
        }

        public async Task<IEnumerable<MovieDTO>> GetMoviesByGenreAsync(string genre)
        {
            var movies = await _unitOfWork.Movies.GetMoviesByGenreAsync(genre);
            return movies.Select(m => MapToDTO(m));
        }

        public async Task<IEnumerable<string>> GetAllGenresAsync()
        {
            return await _unitOfWork.Movies.GetDistinctGenresAsync();
        }

        public async Task<bool> AddMovieAsync(MovieDTO movieDto)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(movieDto.MovieName))
                    throw new ArgumentException("Tên phim không được để trống");

                if (movieDto.Duration <= 0)
                    throw new ArgumentException("Thời lượng phải lớn hơn 0");

                // Map DTO to Entity
                var movie = MapToEntity(movieDto);

                // Add to database
                await _unitOfWork.Movies.AddAsync(movie);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding movie: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateMovieAsync(MovieDTO movieDto)
        {
            try
            {
                // Validation
                if (movieDto.MovieID <= 0)
                    throw new ArgumentException("MovieID không hợp lệ");

                if (string.IsNullOrWhiteSpace(movieDto.MovieName))
                    throw new ArgumentException("Tên phim không được để trống");

                // Get existing movie
                var movie = await _unitOfWork.Movies.GetByIdAsync(movieDto.MovieID);
                if (movie == null)
                    return false;

                // Update properties
                movie.MovieName = movieDto.MovieName;
                movie.Genre = movieDto.Genre;
                movie.Director = movieDto.Director;
                movie.Duration = movieDto.Duration;
                movie.Description = movieDto.Description;
                movie.PosterPath = movieDto.PosterPath;
                movie.ReleaseDate = movieDto.ReleaseDate;
                movie.IsActive = movieDto.IsActive;
                movie.Email = movieDto.Email;

                // Save changes
                _unitOfWork.Movies.Update(movie);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating movie: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteMovieAsync(int id)
        {
            try
            {
                var movie = await _unitOfWork.Movies.GetByIdAsync(id);
                if (movie == null)
                    return false;

                // Soft delete
                movie.IsActive = false;
                _unitOfWork.Movies.Update(movie);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting movie: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> RestoreMovieAsync(int id)
        {
            try
            {
                var movie = await _unitOfWork.Movies.GetByIdAsync(id);
                if (movie == null)
                    return false;

                movie.IsActive = true;
                _unitOfWork.Movies.Update(movie);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error restoring movie: {ex.Message}");
                return false;
            }
        }

        // Helper methods - Mapping
        private MovieDTO MapToDTO(Movie movie)
        {
            return new MovieDTO
            {
                MovieID = movie.MovieID,
                MovieName = movie.MovieName,
                Genre = movie.Genre,
                Director = movie.Director,
                Duration = movie.Duration,
                Description = movie.Description,
                PosterPath = movie.PosterPath,
                ReleaseDate = movie.ReleaseDate,
                IsActive = movie.IsActive,
                Email = movie.Email
            };
        }

        private Movie MapToEntity(MovieDTO dto)
        {
            return new Movie
            {
                MovieID = dto.MovieID,
                MovieName = dto.MovieName,
                Genre = dto.Genre,
                Director = dto.Director,
                Duration = dto.Duration,
                Description = dto.Description,
                PosterPath = dto.PosterPath,
                ReleaseDate = dto.ReleaseDate,
                IsActive = dto.IsActive,
                Email = dto.Email
            };
        }
    }
}