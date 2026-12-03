using Hotell.Data.Database;
using MySqlConnector;

string? password = Environment.GetEnvironmentVariable("HOTELL_DB_PASSWORD");

if (string.IsNullOrEmpty(password))
{
    Console.WriteLine("Databasens lösenord saknas.");
    return;
}

var connectionString = new MySqlConnectionStringBuilder
{
    Server = "comet-direct.usbx.me",
    Port = 17815,
    Database = "yh_dina_Hotellsystem",
    UserID = "yh_dina",
    Password = password
};

var database = new DatabaseConnection(connectionString.ConnectionString);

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