namespace MovieTicketBookingSystem.Interfaces;

public interface IPaymentService
{
    bool ProcessPayment(decimal amount);
}