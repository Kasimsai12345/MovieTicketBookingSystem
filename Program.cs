
using MovieTicketBookingSystem.Models;
using MovieTicketBookingSystem.Interfaces;
using MovieTicketBookingSystem.Services;
using MovieTicketBookingSystem.Exceptions;
Directory.CreateDirectory("Data");
Directory.CreateDirectory("Bookings");

List<Movie> movies = new();
List<Customer> customers = new();

Console.WriteLine("Loading Movies...");
foreach (var line in File.ReadAllLines("Data/movies.txt"))
{
    var data = line.Split('|');

    movies.Add(new Movie
    {
        MovieId = int.Parse(data[0]),
        MovieName = data[1],
        Language = data[2],
        Duration = int.Parse(data[3]),
        TicketPrice = decimal.Parse(data[4])
    });
}

Console.WriteLine("Movies Loaded Successfully");

Console.WriteLine("Loading Customers...");
foreach (var line in File.ReadAllLines("Data/customers.txt"))
{
    var data = line.Split('|');

    customers.Add(new Customer
    {
        CustomerId = int.Parse(data[0]),
        CustomerName = data[1],
        WalletBalance = decimal.Parse(data[2])
    });
}

Console.WriteLine("Customers Loaded Successfully");

while (true)
{
    Console.WriteLine("\n====================================");
    Console.WriteLine("MOVIE TICKET BOOKING SYSTEM");
    Console.WriteLine("====================================");
    Console.WriteLine("1. View Movies");
    Console.WriteLine("2. View Customers");
    Console.WriteLine("3. Book Ticket");
    Console.WriteLine("4. View Booking History");
    Console.WriteLine("5. Exit");

    Console.Write("\nChoose Option : ");

    int choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:

            Console.WriteLine("\nAVAILABLE MOVIES");

            foreach (var movie in movies)
            {
                Console.WriteLine($"\nMovie Id : {movie.MovieId}");
                Console.WriteLine($"Movie Name : {movie.MovieName}");
                Console.WriteLine($"Language : {movie.Language}");
                Console.WriteLine($"Duration : {movie.Duration}");
                Console.WriteLine($"Price : ₹{movie.TicketPrice}");
            }

            break;

        case 2:

            Console.WriteLine("\nCUSTOMERS");

            foreach (var customer in customers)
            {
                Console.WriteLine($"\nCustomer Id : {customer.CustomerId}");
                Console.WriteLine($"Customer Name : {customer.CustomerName}");
                Console.WriteLine($"Balance : ₹{customer.WalletBalance}");
            }

            break;
            
        

            case 3:

try
{
    Console.WriteLine("\nBOOK TICKET");

            Console.WriteLine("\nAvailable Customers");

            foreach (var c in customers)
            {
                Console.WriteLine($"{c.CustomerId}. {c.CustomerName}");
            }

            Console.Write("\nChoose Customer Id : ");
            int customerId = Convert.ToInt32(Console.ReadLine());

            var selectedCustomer =
                customers.FirstOrDefault(c => c.CustomerId == customerId);

            if (selectedCustomer == null)
{
    throw new BookingException(
        "Invalid Customer");
}

            Console.WriteLine("\nAvailable Movies");

            foreach (var m in movies)
            {
                Console.WriteLine($"{m.MovieId}. {m.MovieName}");
            }

            Console.Write("\nChoose Movie Id : ");
            int movieId = Convert.ToInt32(Console.ReadLine());

            var selectedMovie =
                movies.FirstOrDefault(m => m.MovieId == movieId);

            if (selectedMovie == null)
{
    throw new BookingException(
        "Invalid Movie");
}

            Console.WriteLine("\nAvailable Shows");

            foreach (var line in File.ReadAllLines("Data/shows.txt"))
            {
                var showData = line.Split('|');

                if (int.Parse(showData[1]) == movieId)
                {
                    Console.WriteLine(
                        $"{showData[0]}. {showData[3]}");
                }
            }

            Console.Write("\nChoose Show Id : ");
            int showId = Convert.ToInt32(Console.ReadLine());

            string showTime = "";
            string theaterName = "";

            foreach (var line in File.ReadAllLines("Data/shows.txt"))
            {
                var showData = line.Split('|');

                if (int.Parse(showData[0]) == showId)
{
    showTime = showData[3];

    int theaterId = int.Parse(showData[2]);

    foreach (var theaterLine in File.ReadAllLines("Data/theaters.txt"))
    {
        var theaterData = theaterLine.Split('|');

        if (int.Parse(theaterData[0]) == theaterId)
        {
            theaterName = theaterData[1];
            break;
        }
    }

    break;
}
            }

            if (showTime == "")
{
    throw new BookingException(
        "Invalid Show");
}

            Console.Write("\nEnter Ticket Count : ");
            int ticketCount = Convert.ToInt32(Console.ReadLine());

            if (ticketCount <= 0)
{
    throw new BookingException(
        "Invalid Ticket Count");
}

            decimal amount =
                selectedMovie.TicketPrice * ticketCount;

            Console.WriteLine($"\nMovie Price : ₹{selectedMovie.TicketPrice}");
            Console.WriteLine($"Ticket Count : {ticketCount}");
            Console.WriteLine($"Amount : ₹{amount}");

            Console.WriteLine(
                $"\nCustomer Balance : ₹{selectedCustomer.WalletBalance}");

            Console.WriteLine(
                $"Required Amount : ₹{amount}");

            if (selectedCustomer.WalletBalance < amount)
{
    throw new BookingException(
        "Insufficient Balance");
}

            Console.WriteLine("\n1. UPI");
            Console.WriteLine("2. Card");

            Console.Write("\nChoose Payment Option : ");
            int paymentOption =
                Convert.ToInt32(Console.ReadLine());

            IPaymentService paymentService;

if (paymentOption == 1)
{
    paymentService = new UpiPaymentService();
}
else
{
    paymentService = new CardPaymentService();
}

paymentService.ProcessPayment(amount);

            decimal beforeBalance =
                selectedCustomer.WalletBalance;

            selectedCustomer.WalletBalance -= amount;

            Console.WriteLine(
                $"\nBefore Balance : ₹{beforeBalance}");

            Console.WriteLine(
                $"After Balance : ₹{selectedCustomer.WalletBalance}");

            INotificationService notification =
    new EmailNotificationService();

notification.SendNotification(
    "Booking Successful");

            string bookingText =
$@"Customer : {selectedCustomer.CustomerName}

Movie : {selectedMovie.MovieName}

Theater : {theaterName}

Show : {showTime}

Tickets : {ticketCount}

Amount : {amount}

Remaining Balance : {selectedCustomer.WalletBalance}

Date : {DateTime.Now:yyyy-MM-dd}

-----------------------------------

";

            File.AppendAllText(
                "Bookings/bookings.txt",
                bookingText);

            Console.WriteLine(
                "\nBooking Completed Successfully");

            break;
            }
catch (BookingException ex)
{
    Console.WriteLine(
        $"\nBooking Error : {ex.Message}");
}

break;



        case 4:

            Console.WriteLine("\nBOOKING HISTORY\n");

            if (File.Exists("Bookings/bookings.txt"))
            {
                Console.WriteLine(
                    File.ReadAllText("Bookings/bookings.txt"));
            }

            break;

        case 5:

            Console.WriteLine("\nApplication Closed");
            return;

        default:

            Console.WriteLine("Invalid Option");
            break;
    }
}

