using MovieBooking.Core.Entities;

namespace MovieBooking.Core.Interfaces;

public interface IMovieRepository : IRepository<Movie>
{
    Task<Movie?> GetByTitleAsync(string title);
}
