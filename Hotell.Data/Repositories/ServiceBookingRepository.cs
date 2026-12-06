using Dapper;
using Hotell.Core.Models;
using Hotell.Core.Interface;
using Hotell.Data.Database;

namespace Hotell.Data.Repositories;

public class ServiceBookingRepository : IServiceBookingRepository
{
    private readonly DatabaseConnection _database;

    public ServiceBookingRepository(DatabaseConnection database)
    {
        _database = database;
    }

    public List<ServiceBooking> GetAllServiceBookings()
    {
        using var connection = _database.CreateConnection();

        string sql = "SELECT * FROM ServiceBooking ORDER BY StartTime";

        return connection.Query<ServiceBooking>(sql).ToList();
    }

    public List<ServiceBooking> GetServiceBookingsByBookingId(int bookingId)
    {
        using var connection = _database.CreateConnection();

        string sql = "SELECT * FROM ServiceBooking WHERE BookingId = @BookingId";

        return connection.Query<ServiceBooking>(sql, new { BookingId = bookingId }).ToList();
    }

    public void AddServiceBooking(ServiceBooking serviceBooking)
    {
        using var connection = _database.CreateConnection();

        string sql = """
            INSERT INTO ServiceBooking
            (BookingId, ServiceId, StartTime, EndTime, Cancelled)
            VALUES
            (@BookingId, @ServiceId, @StartTime, @EndTime, @Cancelled)
            """;

        connection.Execute(sql, serviceBooking);
    }

    public void CancelServiceBooking(int id)
    {
        using var connection = _database.CreateConnection();

        string sql = """
            UPDATE ServiceBooking
            SET Cancelled = TRUE
            WHERE Id = @Id
            """;

        connection.Execute(sql, new { Id = id });
    }
}