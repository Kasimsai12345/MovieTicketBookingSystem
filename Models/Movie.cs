namespace MovieTicketBookingSystem.Models;

public class Movie
{
    public int MovieId { get; set; }
    public string MovieName { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public int Duration { get; set; }
    public decimal TicketPrice { get; set; }
}