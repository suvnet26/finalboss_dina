using Dapper;
using Hotell.Core.Models;
using Hotell.Core.Interface;
using Hotell.Data.Database;

namespace Hotell.Data.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly DatabaseConnection _database;

    public BookingRepository(DatabaseConnection database)
    {
        _database = database;
    }

    public List<Booking> GetAllBookings()
    {
        using var connection = _database.CreateConnection();

        string sql = "SELECT * FROM Booking ORDER BY BookingCode";

        return connection.Query<Booking>(sql).ToList();
    }

    public Booking? GetBookingById(int id)
    {
        using var connection = _database.CreateConnection();

        string sql = "SELECT * FROM Booking WHERE Id = @Id";

        return connection.QueryFirstOrDefault<Booking>(
            sql, new { Id = id });
    }

    public List<Room> GetAvailableRooms(
        DateTime checkIn, DateTime checkOut)
    {
        using var connection = _database.CreateConnection();

        string sql = """
            SELECT * FROM Room
            WHERE Id NOT IN (
                SELECT RoomToBooking.RoomId
                FROM RoomToBooking
                JOIN Booking ON RoomToBooking.BookingId = Booking.Id
                WHERE Booking.Cancelled = FALSE
                AND RoomToBooking.PlannedCheckInDate < @CheckOut
                AND RoomToBooking.PlannedCheckOutDate > @CheckIn
            )
            ORDER BY RoomNumber
            """;

        return connection.Query<Room>(
            sql,
            new
            {
                CheckIn = checkIn,
                CheckOut = checkOut
            }).ToList();
    }

    public void AddBooking(
        Booking booking, List<RoomToBooking> rooms)
    {
        using var connection = _database.CreateConnection();

        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            string sql = """
                INSERT INTO Booking
                (BookingCode, TotalPrice, Paid, Cancelled, CustomerId, StaffId)
                VALUES
                (@BookingCode, @TotalPrice, @Paid, @Cancelled, @CustomerId, @StaffId)
                """;

            connection.Execute(sql, booking, transaction);

            int bookingId = connection.QuerySingle<int>(
                "SELECT LAST_INSERT_ID()",
                transaction: transaction);

            foreach (var room in rooms)
            {
                room.BookingId = bookingId;

                string roomSql = """
                    INSERT INTO RoomToBooking
                    (PlannedCheckInDate, PlannedCheckOutDate,
                     ActualCheckInDate, ActualCheckOutDate,
                     RoomId, BookingId)
                    VALUES
                    (@PlannedCheckInDate, @PlannedCheckOutDate,
                     @ActualCheckInDate, @ActualCheckOutDate,
                     @RoomId, @BookingId)
                    """;

                connection.Execute(roomSql, room, transaction);
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void UpdateBooking(Booking booking)
    {
        using var connection = _database.CreateConnection();

        string sql = """
            UPDATE Booking
            SET BookingCode = @BookingCode,
                TotalPrice = @TotalPrice,
                Paid = @Paid,
                Cancelled = @Cancelled,
                CustomerId = @CustomerId,
                StaffId = @StaffId
            WHERE Id = @Id
            """;

        connection.Execute(sql, booking);
    }

    public void CancelBooking(int id)
    {
        using var connection = _database.CreateConnection();

        string sql = """
            UPDATE Booking
            SET Cancelled = TRUE
            WHERE Id = @Id
            AND Cancelled = FALSE
            AND Paid = FALSE
            AND NOT EXISTS (
                SELECT 1
                FROM RoomToBooking
                WHERE BookingId = @Id
                AND ActualCheckInDate IS NOT NULL
            )
            """;

        int affectedRows = connection.Execute(
            sql, new { Id = id });

        if (affectedRows == 0)
        {
            throw new InvalidOperationException(
                "Bokningen kan inte avbokas.");
        }
    }
}