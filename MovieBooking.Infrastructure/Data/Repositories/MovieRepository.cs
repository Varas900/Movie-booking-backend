using Microsoft.EntityFrameworkCore;
using MovieBooking.Core.Entities;
using MovieBooking.Core.Interfaces;
using MovieBooking.Infrastructure.Data;

namespace MovieBooking.Infrastructure.Data.Repositories;

public class MovieRepository(MovieBookingDbContext context) : GenericRepository<Movie>(context), IMovieRepository
{
    public async Task<Movie?> GetByTitleAsync(string title)
    {
        return await _context.Movies
            .FirstOrDefaultAsync(m => m.Title.ToLower() == title.ToLower());
    }
}