using Dapper;
using Hotell.Core.Models;
using Hotell.Core.Interface;
using Hotell.Data.Database;

namespace Hotell.Data.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly DatabaseConnection _database;

    public RoomRepository(DatabaseConnection database)
    {
        _database = database;
    }

    public List<Room> GetAllRooms()
    {
        using var connection = _database.CreateConnection();

        string sql = "SELECT * FROM Room ORDER BY RoomNumber";

        return connection.Query<Room>(sql).ToList();
    }

    public Room? GetRoomById(int id)
    {
        using var connection = _database.CreateConnection();

        string sql = "SELECT * FROM Room WHERE Id = @Id";

        return connection.QueryFirstOrDefault<Room>(sql, new { Id = id });
    }

    public List<Room> GetAvailableRooms()
    {
        using var connection = _database.CreateConnection();

        string sql = "SELECT * FROM Room WHERE Status = FALSE ORDER BY RoomNumber";

        return connection.Query<Room>(sql).ToList();
    }

    public List<Room> GetOccupiedRooms()
    {
        using var connection = _database.CreateConnection();

        string sql = "SELECT * FROM Room WHERE Status = TRUE ORDER BY RoomNumber";

        return connection.Query<Room>(sql).ToList();
    }

    public void AddRoom(Room room)
    {
        using var connection = _database.CreateConnection();

        string sql = """
            INSERT INTO Room (RoomNumber, Status, RoomPrice, RoomTypeId)
            VALUES (@RoomNumber, @Status, @RoomPrice, @RoomTypeId)
            """;

        connection.Execute(sql, room);
    }

    public void UpdateRoom(Room room)
    {
        using var connection = _database.CreateConnection();

        string sql = """
            UPDATE Room
            SET RoomNumber = @RoomNumber,
                Status = @Status,
                RoomPrice = @RoomPrice,
                RoomTypeId = @RoomTypeId
            WHERE Id = @Id
            """;

        connection.Execute(sql, room);
    }

    public void DeleteRoom(int id)
    {
        using var connection = _database.CreateConnection();

        string sql = "DELETE FROM Room WHERE Id = @Id";

        connection.Execute(sql, new { Id = id });
    }
}