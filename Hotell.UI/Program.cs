using Hotell.Data.Database;
using Hotell.Data.Repositories;
using Microsoft.Extensions.Configuration;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

string? connectionString = configuration.GetConnectionString("Default");

if (string.IsNullOrEmpty(connectionString))
{
    Console.WriteLine("Anslutningssträngen saknas.");
    return;
}

var database = new DatabaseConnection(connectionString);

try
{
    var roomRepository = new RoomRepository(database);
    var roomTypeRepository = new RoomTypeRepository(database);
    var customerRepository = new CustomerRepository(database);
    var staffRepository = new StaffRepository(database);
    var bookingRepository = new BookingRepository(database);
    var reviewRepository = new ReviewRepository(database);
    var serviceRepository = new ServiceRepository(database);
    var serviceBookingRepository = new ServiceBookingRepository(database);

    Console.WriteLine("Test av repositories");
    Console.WriteLine("-------------------------");

    Console.WriteLine($"Rum: {roomRepository.GetAllRooms().Count}");
    Console.WriteLine($"Rumstyper: {roomTypeRepository.GetAllRoomTypes().Count}");
    Console.WriteLine($"Kunder: {customerRepository.GetAllCustomers().Count}");
    Console.WriteLine($"Personal: {staffRepository.GetAllStaff().Count}");
    Console.WriteLine($"Bokningar: {bookingRepository.GetAllBookings().Count}");
    Console.WriteLine($"Recensioner: {reviewRepository.GetAllReviews().Count}");
    Console.WriteLine($"Tjänster: {serviceRepository.GetAllServices().Count}");
    Console.WriteLine($"Tjänstebokningar: {serviceBookingRepository.GetAllServiceBookings().Count}");
}
catch (Exception ex)
{
    Console.WriteLine("Ett fel uppstod.");
    Console.WriteLine(ex.Message);
}