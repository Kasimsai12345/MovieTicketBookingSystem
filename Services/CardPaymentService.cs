using MovieTicketBookingSystem.Interfaces;

namespace MovieTicketBookingSystem.Services;

public class CardPaymentService : IPaymentService
{
    public bool ProcessPayment(decimal amount)
    {
        Console.WriteLine($"\nCard Payment Successful : ₹{amount}");
        return true;
    }
}