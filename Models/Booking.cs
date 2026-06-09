namespace MovieTicketBookingSystem.Models;

public class Booking
{
    public int BookingId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string MovieName { get; set; } = string.Empty;
    public string TheaterName { get; set; } = string.Empty;
    public string ShowTime { get; set; } = string.Empty;
    public int TicketCount { get; set; }
    public decimal Amount { get; set; }
    public decimal RemainingBalance { get; set; }
    public DateTime BookingDate { get; set; }
}