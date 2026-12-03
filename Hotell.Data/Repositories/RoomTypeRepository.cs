using Dapper;
using Hotell.Core.Models;
using Hotell.Core.Interface;
using Hotell.Data.Database;

namespace Hotell.Data.Repositories;

public class RoomTypeRepository : IRoomTypeRepository
{
    private readonly DatabaseConnection _database;

    public RoomTypeRepository(DatabaseConnection database)
    {
        _database = database;
    }

    public List<RoomType> GetAllRoomTypes()
    {
        using var connection = _database.CreateConnection();

        string sql = "SELECT * FROM RoomType ORDER BY Id";

        return connection.Query<RoomType>(sql).ToList();
    }

    public RoomType? GetRoomTypeById(int id)
    {
        using var connection = _database.CreateConnection();

        string sql = "SELECT * FROM RoomType WHERE Id = @Id";

        return connection.QueryFirstOrDefault<RoomType>(sql, new { Id = id });
    }
}