using Hotell.Core.Interface;

namespace Hotell.UI.Menus;

public class CheckOutMenu
{
    private readonly IBookingRepository _bookingRepository;

    public CheckOutMenu(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public void Show()
    {
        Console.Clear();

        Console.WriteLine("=== Checka ut ===");

        var bookings = _bookingRepository.GetAllBookings();

        var activeBookings = bookings.FindAll(
            b => !b.Cancelled);

        if (activeBookings.Count == 0)
        {
            Console.WriteLine("Inga aktiva bokningar hittades.");
            return;
        }

        foreach (var booking in activeBookings)
        {
            Console.WriteLine(
                $"Id: {booking.Id} | " +
                $"Bokningskod: {booking.BookingCode} | " +
                $"Betald: {(booking.Paid ? "Ja" : "Nej")}");
        }

        Console.Write("Ange bokningens Id: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Felaktigt Id.");
            return;
        }

        var selectedBooking = _bookingRepository.GetBookingById(id);

        if (selectedBooking == null)
        {
            Console.WriteLine("Bokningen hittades inte.");
            return;
        }

        if (selectedBooking.Cancelled)
        {
            Console.WriteLine("Bokningen är avbokad.");
            return;
        }

        Console.WriteLine(
            $"Bokningskod: {selectedBooking.BookingCode}");

        Console.Write("Bekräfta utcheckningen (j/n): ");

        if (Console.ReadLine()?.ToLower() != "j")
        {
            Console.WriteLine("Ingen utcheckning genomfördes.");
            return;
        }

        try
        {
            _bookingRepository.CheckOut(id);

            Console.WriteLine("Gästen har checkats ut.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Det gick inte att checka ut gästen.");
            Console.WriteLine(ex.Message);
        }
    }
}