using Hotell.Core.Interface;
using Hotell.Core.Models;

namespace Hotell.UI.Menus;

public class RoomMenu
{
    private readonly IRoomRepository _roomRepository;

    public RoomMenu(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public void Show()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("=== Hantera rum ===");
            Console.WriteLine("1. Visa alla rum");
            Console.WriteLine("2. Visa lediga rum");
            Console.WriteLine("3. Visa upptagna rum");
            Console.WriteLine("4. Lägg till rum");
            Console.WriteLine("5. Ändra rum");
            Console.WriteLine("6. Ta bort rum");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowRooms(_roomRepository.GetAllRooms());
                    break;

                case "2":
                    ShowRooms(_roomRepository.GetAvailableRooms());
                    break;

                case "3":
                    ShowRooms(_roomRepository.GetOccupiedRooms());
                    break;

                case "4":
                    AddRoom();
                    break;

                case "5":
                    UpdateRoom();
                    break;

                case "6":
                    DeleteRoom();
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

    private void ShowRooms(List<Room> rooms)
    {
        if (rooms.Count == 0)
        {
            Console.WriteLine("Inga rum hittades.");
            return;
        }

        foreach (var room in rooms)
        {
            Console.WriteLine(
                $"Rum: {room.RoomNumber} | " +
                $"Pris: {room.RoomPrice} kr | " +
                $"Status: {(room.Status ? "Upptaget" : "Ledigt")}");
        }
    }

    private void AddRoom()
    {
        Console.Write("Ange rumsnummer: ");

        if (!int.TryParse(Console.ReadLine(), out int roomNumber)
            || roomNumber <= 0)
        {
            Console.WriteLine("Fel rumsnummer.");
            return;
        }

        Console.Write("Ange pris per natt: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal price)
            || price <= 0)
        {
            Console.WriteLine("Fel pris.");
            return;
        }

        Console.WriteLine("1. Enkelrum");
        Console.WriteLine("2. Dubbelrum");
        Console.WriteLine("3. Familjerum");
        Console.Write("Välj rumstyp: ");

        if (!int.TryParse(Console.ReadLine(), out int roomTypeId)
            || roomTypeId < 1 || roomTypeId > 3)
        {
            Console.WriteLine("Fel rumstyp.");
            return;
        }

        var room = new Room
        {
            RoomNumber = roomNumber,
            RoomPrice = price,
            RoomTypeId = roomTypeId,
            Status = false
        };

        try
        {
            _roomRepository.AddRoom(room);
            Console.WriteLine("Rummet har lagts till.");
        }
        catch (Exception)
        {
            Console.WriteLine("Det gick inte att lägga till rummet.");
        }
    }

    private void UpdateRoom()
    {
        var rooms = _roomRepository.GetAllRooms();

        ShowRooms(rooms);

        Console.Write("Ange rumsnummer som du vill ändra: ");

        if (!int.TryParse(Console.ReadLine(), out int roomNumber))
        {
            Console.WriteLine("Fel rumsnummer.");
            return;
        }

        Room? room = rooms.Find(r => r.RoomNumber == roomNumber);

        if (room == null)
        {
            Console.WriteLine("Rummet finns inte.");
            return;
        }

        Console.Write("Ange nytt rumsnummer: ");

        if (!int.TryParse(Console.ReadLine(), out int newRoomNumber)
            || newRoomNumber <= 0)
        {
            Console.WriteLine("Fel rumsnummer.");
            return;
        }

        Console.Write("Ange nytt pris per natt: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal price)
            || price <= 0)
        {
            Console.WriteLine("Fel pris.");
            return;
        }

        Console.WriteLine("1. Enkelrum");
        Console.WriteLine("2. Dubbelrum");
        Console.WriteLine("3. Familjerum");
        Console.Write("Välj rumstyp: ");

        if (!int.TryParse(Console.ReadLine(), out int roomTypeId)
            || roomTypeId < 1 || roomTypeId > 3)
        {
            Console.WriteLine("Fel rumstyp.");
            return;
        }

        room.RoomNumber = newRoomNumber;
        room.RoomPrice = price;
        room.RoomTypeId = roomTypeId;

        try
        {
            _roomRepository.UpdateRoom(room);
            Console.WriteLine("Rummet har uppdaterats.");
        }
        catch (Exception)
        {
            Console.WriteLine("Det gick inte att ändra rummet.");
        }
    }

    private void DeleteRoom()
    {
        var rooms = _roomRepository.GetAllRooms();

        ShowRooms(rooms);

        Console.Write("Ange rumsnummer som du vill ta bort: ");

        if (!int.TryParse(Console.ReadLine(), out int roomNumber))
        {
            Console.WriteLine("Fel rumsnummer.");
            return;
        }

        Room? room = rooms.Find(r => r.RoomNumber == roomNumber);

        if (room == null)
        {
            Console.WriteLine("Rummet finns inte.");
            return;
        }

        if (room.Status)
        {
            Console.WriteLine("Rummet är upptaget och kan inte tas bort.");
            return;
        }

        Console.Write("Vill du ta bort rummet? (j/n): ");

        if (Console.ReadLine()?.ToLower() != "j")
        {
            Console.WriteLine("Rummet har inte tagits bort.");
            return;
        }

        try
        {
            _roomRepository.DeleteRoom(room.Id);
            Console.WriteLine("Rummet har tagits bort.");
        }
        catch (Exception)
        {
            Console.WriteLine("Det gick inte att ta bort rummet.");
        }
    }
}