using MovieBooking.Application.DTOs;
using MovieBooking.Core.Entities;
using MovieBooking.Application.Interfaces;
using MovieBooking.Core.Interfaces;

namespace MovieBooking.Application.Services;

public class MovieManagementService : IMovieManagementService
{
    private readonly IMovieRepository _movieRepository;

    public MovieManagementService(IMovieRepository movieRepository)
    {
        _movieRepository = movieRepository;
    }

    public async Task<(bool success, string message)> CreateMovieAsync(CreateMovieDto movieDto)
    {
        try
        {
            var movie = new Movie
            {
                MovieId = Guid.NewGuid().ToString(),
                Title = movieDto.Title,
                RuntimeMinutes = movieDto.RuntimeMinutes,
                Plot = movieDto.Plot,
                PosterUrl = movieDto.PosterUrl
            };
            await _movieRepository.AddAsync(movie);
            return (true, "Movie created successfully");
        }
        catch (Exception ex)
        {
            return (false, $"Error creating movie: {ex.Message}");
        }
    }

    public async Task<(bool success, string message)> UpdateMovieAsync(string movieId, CreateMovieDto movieDto)
    {
        try
        {
            var movie = await _movieRepository.GetByIdAsync(movieId);
            if (movie == null)
            {
                return (false, "Movie not found");
            }
            movie.Title = movieDto.Title;
            movie.RuntimeMinutes = movieDto.RuntimeMinutes;
            movie.Plot = movieDto.Plot;
            movie.PosterUrl = movieDto.PosterUrl;

            await _movieRepository.UpdateAsync(movie);
            return (true, "Movie updated successfully");
        }
        catch (Exception ex)
        {
            return (false, $"Error updating movie: {ex.Message}");
        }
    }

    public async Task<(bool success, string message)> DeleteMovieAsync(string movieId)
    {
        try
        {
            var movie = await _movieRepository.GetByIdAsync(movieId);
            if (movie == null)
            {
                return (false, "Movie not found");
            }

            // Check if movie has showtimes
            if (movie.Showtimes != null && movie.Showtimes.Any())
            {
                return (false, "Cannot delete movie with existing showtimes");
            }

            await _movieRepository.DeleteAsync(movie);
            return (true, "Movie deleted successfully");
        }
        catch (Exception ex)
        {
            return (false, $"Error deleting movie: {ex.Message}");
        }
    }

    public Task<(bool success, string message)> CreateCinemaAsync(CreateCinemaDto cinemaDto)
    {
        // TODO: Implement actual logic
        return Task.FromResult((true, "Cinema created (stub)"));
    }

    public Task<(bool success, string message)> CreateCinemaRoomAsync(string cinemaId, CreateCinemaRoomDto roomDto)
    {
        // TODO: Implement actual logic
        return Task.FromResult((true, "Cinema room created (stub)"));
    }

    public Task<(bool success, string message)> CreateShowtimeAsync(CreateShowtimeDto showtimeDto)
    {
        // TODO: Implement actual logic
        return Task.FromResult((true, "Showtime created (stub)"));
    }

    public Task<(bool success, string message)> UpdateShowtimeAsync(string showtimeId, CreateShowtimeDto showtimeDto)
    {
        // TODO: Implement actual logic
        return Task.FromResult((true, "Showtime updated (stub)"));
    }
}