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
                    Console.WriteLine("Ändra rum");
                    break;

                case "6":
                    Console.WriteLine("Ta bort rum");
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
}