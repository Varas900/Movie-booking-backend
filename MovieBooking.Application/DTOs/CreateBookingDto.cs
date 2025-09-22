namespace MovieBooking.Application.DTOs;

public class CreateBookingDto
{
    public required string ShowtimeId { get; set; }
    public required string CustomerName { get; set; }
    public required string CustomerEmail { get; set; }
    public int NumberOfSeats { get; set; }
}