using MovieBooking.Core.Entities;

namespace MovieBooking.Core.Interfaces;

public interface IBookingRepository : IRepository<Booking>
{
    Task<IEnumerable<Booking>> GetBookingsForShowtime(string showtimeId);
}