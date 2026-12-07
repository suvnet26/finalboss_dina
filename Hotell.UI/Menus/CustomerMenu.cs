using Hotell.Core.Interface;
using Hotell.Core.Models;

namespace Hotell.UI.Menus;

public class CustomerMenu
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerMenu(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public void Show()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("=== Hantera kunder ===");
            Console.WriteLine("1. Visa alla kunder");
            Console.WriteLine("2. Lägg till kund");
            Console.WriteLine("3. Ändra kund");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowCustomers();
                    break;

                case "2":
                    Console.WriteLine("Lägg till kund");
                    break;

                case "3":
                    Console.WriteLine("Ändra kund");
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

    private void ShowCustomers()
    {
        var customers = _customerRepository.GetAllCustomers();

        if (customers.Count == 0)
        {
            Console.WriteLine("Inga kunder hittades.");
            return;
        }

        foreach (var customer in customers)
        {
            Console.WriteLine(
                $"Id: {customer.Id} | " +
                $"Namn: {customer.Name} | " +
                $"Telefon: {customer.PhoneNumber} | " +
                $"E-post: {customer.Email}");
        }
    }
}