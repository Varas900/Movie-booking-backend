namespace MovieBooking.Application.DTOs;

public class CreateMovieDto
{
    public required string Title { get; set; }
    public int RuntimeMinutes { get; set; }
    public string? Plot { get; set; }
    public string? PosterUrl { get; set; }
}

public class CreateCinemaDto
{
    public required string Name { get; set; }
    public required string Location { get; set; }
}

public class CreateCinemaRoomDto
{
    public required string Name { get; set; }
    public int TotalSeats { get; set; }
}

public class CreateShowtimeDto
{
    public required string MovieId { get; set; }
    public required string CinemaRoomId { get; set; }
    public DateTime StartTime { get; set; }
    public decimal TicketPrice { get; set; }
}