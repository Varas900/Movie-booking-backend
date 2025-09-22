namespace MovieBooking.Core.Entities;

public class Booking
{
    public required string BookingId { get; set; }
    public required string ShowtimeId { get; set; }
    public required string UserId { get; set; }
    public required string CustomerName { get; set; }
    public required string CustomerEmail { get; set; }
    public int NumberOfSeats { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime BookingTime { get; set; } = DateTime.UtcNow;
    public string? PaymentStatus { get; set; }

    // Navigation properties
    public Showtime Showtime { get; set; } = null!;
    public User User { get; set; } = null!;
}