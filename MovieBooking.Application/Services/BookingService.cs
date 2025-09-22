using Microsoft.Extensions.Logging;
using MovieBooking.Application.DTOs;
using MovieBooking.Core.Entities;
using MovieBooking.Core.Interfaces;
using MovieBooking.Application.Interfaces;

namespace MovieBooking.Application.Services;

public class BookingService(
    IShowtimeRepository showtimeRepository,
    IBookingRepository bookingRepository,
    ILogger<BookingService> logger) : IBookingService
{
    public async Task<(bool success, string bookingId, string message)> CreateBookingAsync(CreateBookingDto bookingDto)
    {
        // 1. Kiểm tra suất chiếu
        var showtime = await showtimeRepository.GetByIdAsync(bookingDto.ShowtimeId);
        if (showtime == null)
        {
            return (false, "", "Showtime not found.");
        }

        // 2. Kiểm tra số ghế còn trống
        if (showtime.AvailableSeats < bookingDto.NumberOfSeats)
        {
            return (false, "", "Not enough available seats.");
        }

        // 3. Tính toán giá
        var totalPrice = showtime.TicketPrice * bookingDto.NumberOfSeats;

        // 4. Tạo booking
        var booking = new Booking
        {
            BookingId = Guid.NewGuid().ToString(),
            ShowtimeId = bookingDto.ShowtimeId,
            CustomerName = bookingDto.CustomerName,
            CustomerEmail = bookingDto.CustomerEmail,
            NumberOfSeats = bookingDto.NumberOfSeats,
            TotalPrice = totalPrice,
            PaymentStatus = "Pending",
            UserId = string.Empty // Set to default value
        };
        try
        {
            // 5. Cập nhật số ghế trống và lưu booking (Transaction nên được áp dụng ở đây)
            showtime.AvailableSeats -= bookingDto.NumberOfSeats;

            await bookingRepository.AddAsync(booking);
            await showtimeRepository.UpdateAsync(showtime);

            // (Giả sử đã có Unit of Work pattern hoặc DbContext.SaveChangedAsync được gọi ở tầng trên)
            // _unitOfWork.Commit();

            logger.LogInformation("Booking {BookingId} created successfully for {Email}", booking.BookingId, booking.CustomerEmail);
            return (true, booking.BookingId, "Booking created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating booking for {Email}", bookingDto.CustomerEmail);
            return (false, "", "An error occurred while creating the booking.");
        }
    }
}