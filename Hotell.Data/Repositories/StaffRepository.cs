using Dapper;
using Hotell.Core.Models;
using Hotell.Core.Interface;
using Hotell.Data.Database;

namespace Hotell.Data.Repositories;

public class StaffRepository : IStaffRepository
{
    private readonly DatabaseConnection _database;

    public StaffRepository(DatabaseConnection database)
    {
        _database = database;
    }

    public List<Staff> GetAllStaff()
    {
        using var connection = _database.CreateConnection();

        string sql = "SELECT * FROM Staff ORDER BY Name";

        return connection.Query<Staff>(sql).ToList();
    }

    public Staff? GetStaffById(int id)
    {
        using var connection = _database.CreateConnection();

        string sql = "SELECT * FROM Staff WHERE Id = @Id";

        return connection.QueryFirstOrDefault<Staff>(sql, new { Id = id });
    }
}