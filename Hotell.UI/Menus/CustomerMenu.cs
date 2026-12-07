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
                    AddCustomer();
                    break;

                case "3":
                    UpdateCustomer();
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

    private void AddCustomer()
    {
        Console.Write("Ange namn: ");
        string? name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Du måste ange ett namn.");
            return;
        }

        Console.Write("Ange telefonnummer: ");
        string? phoneNumber = Console.ReadLine();

        Console.Write("Ange e-post: ");
        string? email = Console.ReadLine();

        var customer = new Customer
        {
            Name = name,
            PhoneNumber = phoneNumber,
            Email = email
        };

        try
        {
            _customerRepository.AddCustomer(customer);
            Console.WriteLine("Kunden har lagts till.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Det gick inte att lägga till kunden.");
            Console.WriteLine(ex.Message);
        }
    }

    private void UpdateCustomer()
    {
        ShowCustomers();

        Console.Write("Ange kundens Id: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Felaktigt Id.");
            return;
        }

        var customer = _customerRepository.GetCustomerById(id);

        if (customer == null)
        {
            Console.WriteLine("Kunden hittades inte.");
            return;
        }

        Console.Write("Ange nytt namn: ");
        string? name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Du måste ange ett namn.");
            return;
        }

        Console.Write("Ange nytt telefonnummer: ");
        string? phoneNumber = Console.ReadLine();

        Console.Write("Ange ny e-post: ");
        string? email = Console.ReadLine();

        customer.Name = name;
        customer.PhoneNumber = phoneNumber;
        customer.Email = email;

        try
        {
            _customerRepository.UpdateCustomer(customer);
            Console.WriteLine("Kundens uppgifter har uppdaterats.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Det gick inte att uppdatera kunden.");
            Console.WriteLine(ex.Message);
        }
    }
}