using MovieBooking.Application.DTOs;

namespace MovieBooking.Application.Interfaces
{
    public interface IMovieManagementService
    {
        Task<(bool success, string message)> CreateMovieAsync(CreateMovieDto movieDto);
        Task<(bool success, string message)> UpdateMovieAsync(string movieId, CreateMovieDto movieDto);
        Task<(bool success, string message)> DeleteMovieAsync(string movieId);
        Task<(bool success, string message)> CreateCinemaAsync(CreateCinemaDto cinemaDto);
        Task<(bool success, string message)> CreateCinemaRoomAsync(string cinemaId, CreateCinemaRoomDto roomDto);
        Task<(bool success, string message)> CreateShowtimeAsync(CreateShowtimeDto showtimeDto);
        Task<(bool success, string message)> UpdateShowtimeAsync(string showtimeId, CreateShowtimeDto showtimeDto);
    }
}
