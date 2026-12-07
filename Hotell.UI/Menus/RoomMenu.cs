using Hotell.Core.Interface;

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
                    Console.WriteLine("Visa alla rum");
                    break;

                case "2":
                    Console.WriteLine("Visa lediga rum");
                    break;

                case "3":
                    Console.WriteLine("Visa upptagna rum");
                    break;

                case "4":
                    Console.WriteLine("Lägg till rum");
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
}