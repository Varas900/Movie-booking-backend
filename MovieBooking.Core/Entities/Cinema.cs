namespace MovieBooking.Core.Entities;

public class Cinema
{
    public required string CinemaId { get; set; }
    public required string Name { get; set; }
    public required string Location { get; set; }

    public List<CinemaRoom> Rooms { get; set; } = new();
}