namespace MovieTicketBookingSystem.Models;

public class Customer
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal WalletBalance { get; set; }
}