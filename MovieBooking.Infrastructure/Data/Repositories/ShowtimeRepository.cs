using Microsoft.EntityFrameworkCore;
using MovieBooking.Core.Entities;
using MovieBooking.Core.Interfaces;
using MovieBooking.Infrastructure.Data;

namespace MovieBooking.Infrastructure.Data.Repositories;

public class ShowtimeRepository(MovieBookingDbContext context) : GenericRepository<Showtime>(context), IShowtimeRepository
{
    public async Task<IEnumerable<Showtime>> GetShowtimesByMovieAndDate(string movieId, DateTime date)
    {
        return await _context.Showtimes
            .Where(s => s.MovieId == movieId && s.StartTime.Date == date.Date)
            .ToListAsync();
    }
}