namespace MovieBooking.Core.Entities;

public class CinemaRoom
{
    public required string CinemaRoomId { get; set; }
    public required string CinemaId { get; set; }
    public required string Name { get; set; }
    public int TotalSeats { get; set; } // Số lượng ghế

    // Navigation properties
    public Cinema Cinema { get; set; } = null!;
    public List<Showtime> Showtimes { get; set; } = new();
}