using Hotell.Core.Interface;
using Hotell.Core.Models;

namespace Hotell.UI.Menus;

public class BookingMenu
{
    private readonly IBookingRepository _bookingRepository;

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
                    Console.WriteLine("Visa lediga rum");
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
}