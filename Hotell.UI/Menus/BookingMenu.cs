using Hotell.Core.Interface;
using Hotell.Core.Models;
using Hotell.Core.Services;

namespace Hotell.UI.Menus;

public class BookingMenu
{
    private readonly IBookingRepository _bookingRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IStaffRepository _staffRepository;
    private readonly IRoomRepository _roomRepository;
    private readonly BookingService _bookingService = new BookingService();

    public BookingMenu(
        IBookingRepository bookingRepository,
        ICustomerRepository customerRepository,
        IStaffRepository staffRepository,
        IRoomRepository roomRepository)
    {
        _bookingRepository = bookingRepository;
        _customerRepository = customerRepository;
        _staffRepository = staffRepository;
        _roomRepository = roomRepository;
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
                    CreateBooking();
                    break;

                case "4":
                    RegisterPayment();
                    break;

                case "5":
                    CancelBooking();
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

        Console.WriteLine("=== Alla bokningar ===");

        foreach (var booking in bookings)
        {
            var customer = _customerRepository.GetCustomerById(
                booking.CustomerId);

            var rooms = _bookingRepository.GetRoomsByBookingId(
                booking.Id);

            Console.WriteLine("------------------------------");
            Console.WriteLine($"Id: {booking.Id}");
            Console.WriteLine($"Bokningskod: {booking.BookingCode}");
            Console.WriteLine($"Kund: {customer?.Name ?? "Okänd kund"}");

            foreach (var roomBooking in rooms)
            {
                var room = _roomRepository.GetRoomById(
                    roomBooking.RoomId);

                Console.WriteLine($"Rum: {room?.RoomNumber}");

                Console.WriteLine(
                    $"Planerad incheckning: {roomBooking.PlannedCheckInDate:yyyy-MM-dd HH:mm}");

                Console.WriteLine(
                    $"Planerad utcheckning: {roomBooking.PlannedCheckOutDate:yyyy-MM-dd HH:mm}");

                Console.WriteLine(
                    $"Faktisk incheckning: {roomBooking.ActualCheckInDate?.ToString("yyyy-MM-dd HH:mm") ?? "-"}");

                Console.WriteLine(
                    $"Faktisk utcheckning: {roomBooking.ActualCheckOutDate?.ToString("yyyy-MM-dd HH:mm") ?? "-"}");
            }

            Console.WriteLine($"Totalpris: {booking.TotalPrice} kr");
            Console.WriteLine($"Betald: {(booking.Paid ? "Ja" : "Nej")}");
            Console.WriteLine($"Avbokad: {(booking.Cancelled ? "Ja" : "Nej")}");
        }

        Console.WriteLine("------------------------------");
    }

    private bool TryReadBookingDates(
        out DateTime checkIn,
        out DateTime checkOut,
        bool allowPastDates)
    {
        checkIn = default;
        checkOut = default;

        Console.Write("Ange incheckningsdatum (ÅÅÅÅ-MM-DD): ");

        if (!DateTime.TryParse(Console.ReadLine(), out checkIn))
        {
            Console.WriteLine("Felaktigt datum.");
            return false;
        }

        Console.Write("Ange utcheckningsdatum (ÅÅÅÅ-MM-DD): ");

        if (!DateTime.TryParse(Console.ReadLine(), out checkOut))
        {
            Console.WriteLine("Felaktigt datum.");
            return false;
        }

        checkIn = checkIn.Date.AddHours(14);
        checkOut = checkOut.Date.AddHours(11);

        if (!allowPastDates && checkIn.Date < DateTime.Today)
        {
            Console.WriteLine("Incheckningsdatum får inte vara i det förflutna.");
            return false;
        }

        if (!_bookingService.IsValidBookingDates(checkIn, checkOut))
        {
            Console.WriteLine("Utcheckningsdatum måste vara efter incheckningsdatum.");
            return false;
        }

        return true;
    }

    private void ShowAvailableRooms()
    {
        if (!TryReadBookingDates(
            out DateTime checkIn,
            out DateTime checkOut,
            true))
        {
            return;
        }

        var rooms = _bookingRepository.GetAvailableRooms(checkIn, checkOut);

        if (rooms.Count == 0)
        {
            Console.WriteLine("Inga lediga rum hittades.");
            return;
        }

        Console.WriteLine("=== Lediga rum ===");
        Console.WriteLine($"Antal lediga rum: {rooms.Count}");

        foreach (var room in rooms)
        {
            Console.WriteLine(
                $"Rum: {room.RoomNumber} | " +
                $"Pris per natt: {room.RoomPrice} kr");
        }
    }

    private Customer? SelectCustomer()
    {
        var customers = _customerRepository.GetAllCustomers();

        foreach (var customer in customers)
        {
            Console.WriteLine($"Id: {customer.Id} | Namn: {customer.Name}");
        }

        Console.Write("Ange kundens Id: ");

        if (!int.TryParse(Console.ReadLine(), out int customerId))
        {
            Console.WriteLine("Felaktigt Id.");
            return null;
        }

        var selectedCustomer = _customerRepository.GetCustomerById(customerId);

        if (selectedCustomer == null)
        {
            Console.WriteLine("Kunden hittades inte.");
            return null;
        }

        return selectedCustomer;
    }

    private Room? SelectRoom(DateTime checkIn, DateTime checkOut)
    {
        var rooms = _bookingRepository.GetAvailableRooms(checkIn, checkOut);

        if (rooms.Count == 0)
        {
            Console.WriteLine("Inga lediga rum hittades.");
            return null;
        }

        Console.WriteLine("=== Lediga rum ===");

        foreach (var room in rooms)
        {
            Console.WriteLine(
                $"Rum: {room.RoomNumber} | " +
                $"Pris per natt: {room.RoomPrice} kr");
        }

        Console.Write("Ange rumsnummer: ");

        if (!int.TryParse(Console.ReadLine(), out int roomNumber))
        {
            Console.WriteLine("Felaktigt rumsnummer.");
            return null;
        }

        var selectedRoom = rooms.Find(r => r.RoomNumber == roomNumber);

        if (selectedRoom == null)
        {
            Console.WriteLine("Rummet är inte tillgängligt.");
            return null;
        }

        return selectedRoom;
    }

    private Staff? SelectStaff()
    {
        Console.WriteLine("=== Personal ===");

        var staff = _staffRepository.GetAllStaff();

        foreach (var employee in staff)
        {
            Console.WriteLine($"Id: {employee.Id} | Namn: {employee.Name}");
        }

        Console.Write("Ange personalens Id: ");

        if (!int.TryParse(Console.ReadLine(), out int staffId))
        {
            Console.WriteLine("Felaktigt Id.");
            return null;
        }

        var selectedStaff = _staffRepository.GetStaffById(staffId);

        if (selectedStaff == null)
        {
            Console.WriteLine("Personalen hittades inte.");
            return null;
        }

        return selectedStaff;
    }

    private void CreateBooking()
    {
        Console.WriteLine("=== Skapa bokning ===");

        var selectedCustomer = SelectCustomer();

        if (selectedCustomer == null)
        {
            return;
        }

        if (!TryReadBookingDates(
            out DateTime checkIn,
            out DateTime checkOut,
            false))
        {
            return;
        }

        var selectedRoom = SelectRoom(checkIn, checkOut);

        if (selectedRoom == null)
        {
            return;
        }

        var selectedStaff = SelectStaff();

        if (selectedStaff == null)
        {
            return;
        }

        Console.Write("Ange bokningskod: ");
        string? bookingCode = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(bookingCode))
        {
            Console.WriteLine("Du måste ange en bokningskod.");
            return;
        }

        decimal totalPrice = _bookingService.CalculateTotalPrice(
            selectedRoom.RoomPrice, checkIn, checkOut);

        var booking = new Booking
        {
            BookingCode = bookingCode,
            TotalPrice = totalPrice,
            Paid = false,
            Cancelled = false,
            CustomerId = selectedCustomer.Id,
            StaffId = selectedStaff.Id
        };

        var roomToBooking = new RoomToBooking
        {
            RoomId = selectedRoom.Id,
            PlannedCheckInDate = checkIn,
            PlannedCheckOutDate = checkOut,
            ActualCheckInDate = null,
            ActualCheckOutDate = null
        };

        Console.WriteLine($"Kund: {selectedCustomer.Name}");
        Console.WriteLine($"Rum: {selectedRoom.RoomNumber}");
        Console.WriteLine($"Totalpris: {totalPrice} kr");

        Console.Write("Bekräfta bokningen (j/n): ");

        if (Console.ReadLine()?.ToLower() != "j")
        {
            Console.WriteLine("Ingen bokning skapades.");
            return;
        }

        SaveBooking(booking, roomToBooking);
    }

    private void SaveBooking(
        Booking booking,
        RoomToBooking roomToBooking)
    {
        try
        {
            var availableRooms = _bookingRepository.GetAvailableRooms(
                roomToBooking.PlannedCheckInDate,
                roomToBooking.PlannedCheckOutDate);

            if (!availableRooms.Exists(r => r.Id == roomToBooking.RoomId))
            {
                Console.WriteLine("Rummet är inte längre tillgängligt.");
                return;
            }

            _bookingRepository.AddBooking(
                booking, new List<RoomToBooking> { roomToBooking });

            Console.WriteLine("Bokningen har skapats.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Det gick inte att skapa bokningen.");
            Console.WriteLine(ex.Message);
        }
    }

    private void RegisterPayment()
    {
        Console.WriteLine("=== Registrera betalning ===");

        var bookings = _bookingRepository.GetAllBookings();

        var unpaidBookings = bookings.FindAll(
            b => !b.Paid && !b.Cancelled);

        if (unpaidBookings.Count == 0)
        {
            Console.WriteLine("Inga obetalda bokningar hittades.");
            return;
        }

        foreach (var booking in unpaidBookings)
        {
            Console.WriteLine(
                $"Id: {booking.Id} | " +
                $"Bokningskod: {booking.BookingCode} | " +
                $"Totalpris: {booking.TotalPrice} kr");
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

        if (selectedBooking.Paid)
        {
            Console.WriteLine("Bokningen är redan betald.");
            return;
        }

        Console.WriteLine($"Belopp: {selectedBooking.TotalPrice} kr");
        Console.Write("Bekräfta betalningen (j/n): ");

        if (Console.ReadLine()?.ToLower() != "j")
        {
            Console.WriteLine("Ingen betalning registrerades.");
            return;
        }

        try
        {
            selectedBooking.Paid = true;

            _bookingRepository.UpdateBooking(selectedBooking);

            Console.WriteLine("Betalningen har registrerats.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Det gick inte att registrera betalningen.");
            Console.WriteLine(ex.Message);
        }
    }

    private void CancelBooking()
    {
        Console.WriteLine("=== Avboka bokning ===");

        var bookings = _bookingRepository.GetAllBookings();

        var activeBookings = bookings.FindAll(
            b => !b.Cancelled && !b.Paid);

        if (activeBookings.Count == 0)
        {
            Console.WriteLine("Inga obetalda bokningar hittades.");
            return;
        }

        foreach (var booking in activeBookings)
        {
            Console.WriteLine(
                $"Id: {booking.Id} | " +
                $"Bokningskod: {booking.BookingCode} | " +
                $"Totalpris: {booking.TotalPrice} kr");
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
            Console.WriteLine("Bokningen är redan avbokad.");
            return;
        }

        if (selectedBooking.Paid)
        {
            Console.WriteLine("En betald bokning kan inte avbokas.");
            return;
        }

        Console.WriteLine($"Bokningskod: {selectedBooking.BookingCode}");
        Console.Write("Vill du avboka bokningen (j/n): ");

        if (Console.ReadLine()?.ToLower() != "j")
        {
            Console.WriteLine("Bokningen har inte avbokats.");
            return;
        }

        try
        {
            _bookingRepository.CancelBooking(id);

            Console.WriteLine("Bokningen har avbokats.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Det gick inte att avboka bokningen.");
            Console.WriteLine(ex.Message);
        }
    }
}