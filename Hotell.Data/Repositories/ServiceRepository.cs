using Dapper;
using Hotell.Core.Models;
using Hotell.Core.Interface;
using Hotell.Data.Database;

namespace Hotell.Data.Repositories;

public class ServiceRepository : IServiceRepository
{
    private readonly DatabaseConnection _database;

    public ServiceRepository(DatabaseConnection database)
    {
        _database = database;
    }

    public List<Service> GetAllServices()
    {
        using var connection = _database.CreateConnection();

        string sql = "SELECT * FROM Service ORDER BY Name";

        return connection.Query<Service>(sql).ToList();
    }

    public Service? GetServiceById(int id)
    {
        using var connection = _database.CreateConnection();

        string sql = "SELECT * FROM Service WHERE Id = @Id";

        return connection.QueryFirstOrDefault<Service>(sql, new { Id = id });
    }
}