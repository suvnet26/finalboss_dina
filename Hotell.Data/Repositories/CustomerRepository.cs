using Dapper;
using Hotell.Core.Models;
using Hotell.Core.Interface;
using Hotell.Data.Database;

namespace Hotell.Data.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly DatabaseConnection _Database; 
    
    public CustomerRepository(DatabaseConnection database)
    {
        _Database = database;
    }

    public List<Customer> GetAllCustomers()
    {
        using var connection = _Database.CreateConnection();
        string sql = "SELECT * FROM Customer ORDER BY Name";
        return connection.Query<Customer>(sql).ToList();
    }
    public Customer? GetCustomerById(int id)
    {
        using var connection = _Database.CreateConnection();
        string sql = "SELECT * FROM Customer WHERE Id = @Id";
        
        return connection.QueryFirstOrDefault<Customer>(sql, new { Id = id});
    }

    public void AddCustomer(Customer customer)
    {
        using var connection = _Database.CreateConnection();

        string sql = """ 
            INSERT INTO Customer (Name, PhonNumber, Email)
            VALUES (@Name, @PhoneNumber, @Email)
            """;

        connection.Execute(sql, customer);
   }

   public void UpdateCustomer(Customer customer)
    {
        using var connection = _Database.CreateConnection();

        string sql = """
            UPDATE Customer
           SET Name = @Name, 
            PhoneNumber = @PhoneNumber,
            Email = @Email
            WHERE Id = @Id
         """;

        connection.Execute(sql,customer);
    }
}
