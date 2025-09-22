using MovieBooking.Application.DTOs;

namespace MovieBooking.Application.Interfaces;

public interface IBookingService
{
    Task<(bool success, string bookingId, string message)> CreateBookingAsync(CreateBookingDto bookingDto);
}
