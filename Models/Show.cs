namespace MovieTicketBookingSystem.Models;

public class Show
{
    public int ShowId { get; set; }
    public int MovieId { get; set; }
    public int TheaterId { get; set; }
    public string ShowTime { get; set; } = string.Empty;
}