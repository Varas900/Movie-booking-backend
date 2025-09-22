using Microsoft.EntityFrameworkCore;
using MovieBooking.Core.Entities;
using MovieBooking.Core.Interfaces;
using MovieBooking.Infrastructure.Data;

namespace MovieBooking.Infrastructure.Data.Repositories;

public class BookingRepository(MovieBookingDbContext context) : GenericRepository<Booking>(context), IBookingRepository
{
    public async Task<IEnumerable<Booking>> GetBookingsForShowtime(string showtimeId)
    {
        return await _context.Bookings
            .Where(b => b.ShowtimeId == showtimeId)
            .ToListAsync();
    }
}