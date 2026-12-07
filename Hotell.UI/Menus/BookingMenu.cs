using Hotell.Core.Interface;
using Hotell.Core.Models;
using Hotell.Core.Services;

namespace Hotell.UI.Menus;

public class BookingMenu
{
    private readonly IBookingRepository _bookingRepository;
    private readonly BookingService _bookingService = new BookingService();

    public BookingMenu(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public void Show()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("=== Hantera bokningar ===");
            Console.WriteLine("1. Visa alla bokningar");
            Console.WriteLine("2. Visa lediga rum för valda datum");
            Console.WriteLine("3. Skapa bokning");
            Console.WriteLine("4. Registrera betalning");
            Console.WriteLine("5. Avboka bokning");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowBookings();
                    break;

                case "2":
                    ShowAvailableRooms();
                    break;

                case "3":
                    Console.WriteLine("Skapa bokning");
                    break;

                case "4":
                    Console.WriteLine("Registrera betalning");
                    break;

                case "5":
                    Console.WriteLine("Avboka bokning");
                    break;

                case "0":
                    running = false;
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
    }

    private void ShowBookings()
    {
        var bookings = _bookingRepository.GetAllBookings();

        if (bookings.Count == 0)
        {
            Console.WriteLine("Inga bokningar hittades.");
            return;
        }

        foreach (var booking in bookings)
        {
            Console.WriteLine(
                $"Id: {booking.Id} | " +
                $"Bokningskod: {booking.BookingCode} | " +
                $"Totalpris: {booking.TotalPrice} kr | " +
                $"Betald: {(booking.Paid ? "Ja" : "Nej")} | " +
                $"Avbokad: {(booking.Cancelled ? "Ja" : "Nej")}");
        }
    }

    private void ShowAvailableRooms()
    {
        Console.Write("Ange incheckningsdatum (ÅÅÅÅ-MM-DD): ");

        if (!DateTime.TryParse(Console.ReadLine(), out DateTime checkIn))
        {
            Console.WriteLine("Felaktigt datum.");
            return;
        }

        Console.Write("Ange utcheckningsdatum (ÅÅÅÅ-MM-DD): ");

        if (!DateTime.TryParse(Console.ReadLine(), out DateTime checkOut))
        {
            Console.WriteLine("Felaktigt datum.");
            return;
        }

        checkIn = checkIn.Date.AddHours(14);
        checkOut = checkOut.Date.AddHours(11);

        if (!_bookingService.IsValidBookingDates(checkIn, checkOut))
        {
            Console.WriteLine("Utcheckningsdatum måste vara efter incheckningsdatum.");
            return;
        }

        var rooms = _bookingRepository.GetAvailableRooms(checkIn, checkOut);

        if (rooms.Count == 0)
        {
            Console.WriteLine("Inga lediga rum hittades.");
            return;
        }

        Console.WriteLine("=== Lediga rum ===");

        foreach (var room in rooms)
        {
            Console.WriteLine(
                $"Rum: {room.RoomNumber} | " +
                $"Pris per natt: {room.RoomPrice} kr");
        }
    }
}