using Hotell.Core.Interface;
using Hotell.Core.Models;

namespace Hotell.UI.Menus;

public class ServiceMenu
{
    private readonly IServiceRepository _serviceRepository;
    private readonly IServiceBookingRepository _serviceBookingRepository;
    private readonly IBookingRepository _bookingRepository;

    public ServiceMenu(
        IServiceRepository serviceRepository,
        IServiceBookingRepository serviceBookingRepository,
        IBookingRepository bookingRepository)
    {
        _serviceRepository = serviceRepository;
        _serviceBookingRepository = serviceBookingRepository;
        _bookingRepository = bookingRepository;
    }

    public void Show()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("=== Hantera tjänster ===");
            Console.WriteLine("1. Visa alla tjänster");
            Console.WriteLine("2. Visa bokade tjänster");
            Console.WriteLine("3. Boka tjänst");
            Console.WriteLine("4. Avboka tjänst");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowServices();
                    break;

                case "2":
                    ShowServiceBookings();
                    break;

                case "3":
                    BookService();
                    break;

                case "4":
                    CancelServiceBooking();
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

    private void ShowServices()
    {
        var services = _serviceRepository.GetAllServices();

        if (services.Count == 0)
        {
            Console.WriteLine("Inga tjänster hittades.");
            return;
        }

        foreach (var service in services)
        {
            Console.WriteLine(
                $"Id: {service.Id} | " +
                $"Tjänst: {service.Name} | " +
                $"Pris: {service.Price} kr | " +
                $"Tid: {service.DurationMinutes} minuter | " +
                $"Beskrivning: {service.Description}");
        }
    }

    private void ShowServiceBookings()
    {
        var serviceBookings =
            _serviceBookingRepository.GetAllServiceBookings();

        if (serviceBookings.Count == 0)
        {
            Console.WriteLine("Inga bokade tjänster hittades.");
            return;
        }

        foreach (var serviceBooking in serviceBookings)
        {
            var service = _serviceRepository.GetServiceById(
                serviceBooking.ServiceId);

            var booking = _bookingRepository.GetBookingById(
                serviceBooking.BookingId);

            Console.WriteLine(
                $"Id: {serviceBooking.Id} | " +
                $"Bokningskod: {booking?.BookingCode} | " +
                $"Tjänst: {service?.Name} | " +
                $"Pris: {service?.Price} kr | " +
                $"Start: {serviceBooking.StartTime:yyyy-MM-dd HH:mm} | " +
                $"Slut: {serviceBooking.EndTime:yyyy-MM-dd HH:mm} | " +
                $"Avbokad: {(serviceBooking.Cancelled || booking?.Cancelled == true ? "Ja" : "Nej")}");
        }
    }

    private void BookService()
    {
        Console.WriteLine("=== Boka tjänst ===");

        var bookings = _bookingRepository.GetAllBookings()
            .FindAll(b => !b.Cancelled);

        if (bookings.Count == 0)
        {
            Console.WriteLine("Inga bokningar hittades.");
            return;
        }

        foreach (var booking in bookings)
        {
            Console.WriteLine(
                $"Id: {booking.Id} | " +
                $"Bokningskod: {booking.BookingCode}");
        }

        Console.Write("Ange bokningens Id: ");

        if (!int.TryParse(Console.ReadLine(), out int bookingId))
        {
            Console.WriteLine("Felaktigt Id.");
            return;
        }

        var selectedBooking = bookings.Find(b => b.Id == bookingId);

        if (selectedBooking == null)
        {
            Console.WriteLine("Bokningen hittades inte eller är avbokad.");
            return;
        }

        var rooms = _bookingRepository.GetRoomsByBookingId(
            bookingId);

        var activeRooms = rooms.FindAll(r =>
            r.ActualCheckOutDate == null &&
            r.PlannedCheckOutDate > DateTime.Now);

        if (activeRooms.Count == 0)
        {
            Console.WriteLine("Bokningen är avslutad eller har passerat.");
            return;
        }

        Console.WriteLine("Bokningsperiod:");

        foreach (var room in activeRooms)
        {
            Console.WriteLine(
                $"Från: {room.PlannedCheckInDate:yyyy-MM-dd HH:mm} | " +
                $"Till: {room.PlannedCheckOutDate:yyyy-MM-dd HH:mm}");
        }

        ShowServices();

        Console.Write("Ange tjänstens Id: ");

        if (!int.TryParse(Console.ReadLine(), out int serviceId))
        {
            Console.WriteLine("Felaktigt Id.");
            return;
        }

        var service = _serviceRepository.GetServiceById(serviceId);

        if (service == null)
        {
            Console.WriteLine("Tjänsten hittades inte.");
            return;
        }

        Console.Write("Ange starttid (yyyy-MM-dd HH:mm): ");

        if (!DateTime.TryParse(Console.ReadLine(), out DateTime startTime))
        {
            Console.WriteLine("Felaktigt datum eller tid.");
            return;
        }

        if (startTime < DateTime.Now)
        {
            Console.WriteLine("Starttiden får inte vara i det förflutna.");
            return;
        }

        DateTime endTime = startTime.AddMinutes(
            service.DurationMinutes);

        bool validPeriod = activeRooms.Exists(r =>
            startTime >= r.PlannedCheckInDate &&
            endTime <= r.PlannedCheckOutDate);

        if (!validPeriod)
        {
            Console.WriteLine("Tjänsten måste bokas inom hotellets bokningsperiod.");
            return;
        }

        var serviceBookings =
            _serviceBookingRepository.GetAllServiceBookings();

        foreach (var existingBooking in serviceBookings)
        {
            if (existingBooking.ServiceId == serviceId &&
                !existingBooking.Cancelled &&
                existingBooking.StartTime < endTime &&
                existingBooking.EndTime > startTime)
            {
                var hotelBooking = _bookingRepository.GetBookingById(
                    existingBooking.BookingId);

                if (hotelBooking != null && !hotelBooking.Cancelled)
                {
                    Console.WriteLine("Tjänsten är redan bokad under denna tid.");
                    return;
                }
            }
        }

        Console.WriteLine($"Tjänst: {service.Name}");
        Console.WriteLine($"Pris: {service.Price} kr");
        Console.WriteLine($"Start: {startTime:yyyy-MM-dd HH:mm}");
        Console.WriteLine($"Slut: {endTime:yyyy-MM-dd HH:mm}");

        Console.Write("Vill du boka tjänsten? (j/n): ");

        if (Console.ReadLine()?.ToLower() != "j")
        {
            Console.WriteLine("Bokningen avbröts.");
            return;
        }

        var serviceBooking = new ServiceBooking
        {
            BookingId = bookingId,
            ServiceId = serviceId,
            StartTime = startTime,
            EndTime = endTime,
            Cancelled = false
        };

        try
        {
            _serviceBookingRepository.AddServiceBooking(serviceBooking);

            Console.WriteLine("Tjänsten har bokats.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Det gick inte att boka tjänsten.");
            Console.WriteLine(ex.Message);
        }
    }

    private void CancelServiceBooking()
    {
        Console.WriteLine("=== Avboka tjänst ===");

        var serviceBookings =
            _serviceBookingRepository.GetAllServiceBookings();

        var activeBookings = new List<ServiceBooking>();

        foreach (var serviceBooking in serviceBookings)
        {
            var booking = _bookingRepository.GetBookingById(
                serviceBooking.BookingId);

            if (!serviceBooking.Cancelled &&
                serviceBooking.StartTime > DateTime.Now &&
                booking != null &&
                !booking.Cancelled)
            {
                activeBookings.Add(serviceBooking);
            }
        }

        if (activeBookings.Count == 0)
        {
            Console.WriteLine("Inga tjänster kan avbokas.");
            return;
        }

        foreach (var serviceBooking in activeBookings)
        {
            var service = _serviceRepository.GetServiceById(
                serviceBooking.ServiceId);

            var booking = _bookingRepository.GetBookingById(
                serviceBooking.BookingId);

            Console.WriteLine(
                $"Id: {serviceBooking.Id} | " +
                $"Bokningskod: {booking?.BookingCode} | " +
                $"Tjänst: {service?.Name} | " +
                $"Start: {serviceBooking.StartTime:yyyy-MM-dd HH:mm}");
        }

        Console.Write("Ange tjänstebokningens Id: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Felaktigt Id.");
            return;
        }

        var selectedBooking = activeBookings.Find(b => b.Id == id);

        if (selectedBooking == null)
        {
            Console.WriteLine("Tjänstebokningen kan inte avbokas.");
            return;
        }

        Console.Write("Vill du avboka tjänsten? (j/n): ");

        if (Console.ReadLine()?.ToLower() != "j")
        {
            Console.WriteLine("Avbokningen avbröts.");
            return;
        }

        try
        {
            _serviceBookingRepository.CancelServiceBooking(id);

            Console.WriteLine("Tjänsten har avbokats.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Det gick inte att avboka tjänsten.");
            Console.WriteLine(ex.Message);
        }
    }
}