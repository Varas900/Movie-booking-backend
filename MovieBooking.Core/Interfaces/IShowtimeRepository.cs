using MovieBooking.Core.Entities;

namespace MovieBooking.Core.Interfaces;

public interface IShowtimeRepository : IRepository<Showtime>
{
    Task<IEnumerable<Showtime>> GetShowtimesByMovieAndDate(string movieId, DateTime date);
}