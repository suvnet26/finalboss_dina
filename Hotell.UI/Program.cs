using Hotell.Data.Database;
using Hotell.Data.Repositories;
using Hotell.UI.Menus;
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

var roomRepository = new RoomRepository(database);
var roomTypeRepository = new RoomTypeRepository(database);
var customerRepository = new CustomerRepository(database);
var staffRepository = new StaffRepository(database);
var bookingRepository = new BookingRepository(database);
var reviewRepository = new ReviewRepository(database);
var serviceRepository = new ServiceRepository(database);
var serviceBookingRepository = new ServiceBookingRepository(database);

var roomMenu = new RoomMenu(roomRepository);
var customerMenu = new CustomerMenu(customerRepository);

var bookingMenu = new BookingMenu(
    bookingRepository,
    customerRepository,
    staffRepository,
    roomRepository);

var checkInMenu = new CheckInMenu(bookingRepository);
var checkOutMenu = new CheckOutMenu(bookingRepository);

var reviewMenu = new ReviewMenu(
    reviewRepository,
    bookingRepository);

var serviceMenu = new ServiceMenu(
    serviceRepository,
    serviceBookingRepository,
    bookingRepository);

bool running = true;

while (running)
{
    Console.Clear();

    Console.WriteLine("==============================");
    Console.WriteLine("        HOTELLSYSTEM");
    Console.WriteLine("==============================");
    Console.WriteLine("1. Hantera rum");
    Console.WriteLine("2. Hantera kunder");
    Console.WriteLine("3. Hantera bokningar");
    Console.WriteLine("4. Checka in");
    Console.WriteLine("5. Checka ut");
    Console.WriteLine("6. Hantera recensioner");
    Console.WriteLine("7. Hantera tjänster");
    Console.WriteLine("0. Avsluta");
    Console.WriteLine("==============================");
    Console.Write("Välj ett alternativ: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            roomMenu.Show();
            continue;

        case "2":
            customerMenu.Show();
            continue;

        case "3":
            bookingMenu.Show();
            continue;

        case "4":
            checkInMenu.Show();
            break;

        case "5":
            checkOutMenu.Show();
            break;

        case "6":
            reviewMenu.Show();
            continue;

        case "7":
            serviceMenu.Show();
            continue;

        case "0":
            running = false;
            Console.WriteLine("Programmet avslutas.");
            break;

        default:
            Console.WriteLine("Fel val, försök igen.");
            break;
    }

    if (running)
    {
        Console.WriteLine("Tryck på Enter för att fortsätta.");
        Console.ReadLine();
    }
}