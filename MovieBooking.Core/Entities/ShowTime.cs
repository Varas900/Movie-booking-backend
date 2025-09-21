namespace MovieBooking.Core.Entities;

public class Showtime
{
    public required string ShowtimeId { get; set; }
    public required string MovieId { get; set; }
    public required string CinemaRoomId { get; set; }
    public DateTime StartTime { get; set; }
    public decimal TicketPrice { get; set; }
    public int AvailableSeats { get; set; } // Số ghế còn trống

    // Navigation properties
    public Movie Movie { get; set; } = null!;
    public CinemaRoom CinemaRoom { get; set; } = null!;
    public List<Booking> Bookings { get; set; } = new();
}