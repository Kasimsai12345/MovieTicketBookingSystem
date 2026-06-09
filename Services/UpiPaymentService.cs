using MovieTicketBookingSystem.Interfaces;

namespace MovieTicketBookingSystem.Services;

public class UpiPaymentService : IPaymentService
{
    public bool ProcessPayment(decimal amount)
    {
        Console.WriteLine($"\nUPI Payment Successful : ₹{amount}");
        return true;
    }
}
