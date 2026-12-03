using Hotell.Data.Database;
using Microsoft.Extensions.Configuration;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

string? connectionString = configuration.GetConnectionString("Default");

if (string.IsNullOrEmpty(connectionString))
{
    Console.WriteLine("Anslutningssträngen saknas.");
    return;
}

var database = new DatabaseConnection(connectionString);

try
{
    using var connection = database.CreateConnection();
    connection.Open();

    Console.WriteLine("Anslutningen till databasen lyckades!");
}
catch (Exception ex)
{
    Console.WriteLine("Kunde inte ansluta till databasen.");
    Console.WriteLine(ex.Message);
}