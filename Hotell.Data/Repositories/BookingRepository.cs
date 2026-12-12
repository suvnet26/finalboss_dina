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

        string sql = """
            SELECT *
            FROM Booking
            ORDER BY BookingCode
            """;

        return connection.Query<Booking>(sql).ToList();
    }

    public Booking? GetBookingById(int id)
    {
        using var connection = _database.CreateConnection();

        string sql = """
            SELECT *
            FROM Booking
            WHERE Id = @Id
            """;

        return connection.QueryFirstOrDefault<Booking>(
            sql,
            new { Id = id });
    }

    public List<Room> GetAvailableRooms(
        DateTime checkIn, DateTime checkOut)
    {
        using var connection = _database.CreateConnection();

        string sql = """
            SELECT *
            FROM Room
            WHERE Id NOT IN (
                SELECT RoomToBooking.RoomId
                FROM RoomToBooking
                JOIN Booking
                    ON RoomToBooking.BookingId = Booking.Id
                WHERE Booking.Cancelled = FALSE
                AND RoomToBooking.ActualCheckOutDate IS NULL
                AND (
                    (RoomToBooking.PlannedCheckInDate < @CheckOut
                    AND RoomToBooking.PlannedCheckOutDate > @CheckIn)
                    OR RoomToBooking.ActualCheckInDate IS NOT NULL
                )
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
            string bookingSql = """
                INSERT INTO Booking
                (
                    BookingCode,
                    TotalPrice,
                    Paid,
                    Cancelled,
                    CustomerId,
                    StaffId
                )
                VALUES
                (
                    @BookingCode,
                    @TotalPrice,
                    @Paid,
                    @Cancelled,
                    @CustomerId,
                    @StaffId
                )
                """;

            connection.Execute(
                bookingSql,
                booking,
                transaction);

            int bookingId = connection.QuerySingle<int>(
                "SELECT LAST_INSERT_ID()",
                transaction: transaction);

            string roomSql = """
                INSERT INTO RoomToBooking
                (
                    PlannedCheckInDate,
                    PlannedCheckOutDate,
                    ActualCheckInDate,
                    ActualCheckOutDate,
                    RoomId,
                    BookingId
                )
                VALUES
                (
                    @PlannedCheckInDate,
                    @PlannedCheckOutDate,
                    @ActualCheckInDate,
                    @ActualCheckOutDate,
                    @RoomId,
                    @BookingId
                )
                """;

            foreach (var room in rooms)
            {
                room.BookingId = bookingId;

                connection.Execute(
                    roomSql,
                    room,
                    transaction);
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
            sql,
            new { Id = id });

        if (affectedRows == 0)
        {
            throw new InvalidOperationException(
                "Bokningen kan inte avbokas.");
        }
    }

    public void CheckIn(int bookingId)
    {
        using var connection = _database.CreateConnection();

        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            string bookingSql = """
                SELECT *
                FROM Booking
                WHERE Id = @BookingId
                FOR UPDATE
                """;

            var booking = connection.QueryFirstOrDefault<Booking>(
                bookingSql,
                new { BookingId = bookingId },
                transaction);

            if (booking == null)
            {
                throw new InvalidOperationException(
                    "Bokningen hittades inte.");
            }

            if (booking.Cancelled)
            {
                throw new InvalidOperationException(
                    "Bokningen är avbokad.");
            }

            string roomsSql = """
                SELECT *
                FROM RoomToBooking
                WHERE BookingId = @BookingId
                """;

            var rooms = connection.Query<RoomToBooking>(
                roomsSql,
                new { BookingId = bookingId },
                transaction).ToList();

            if (rooms.Count == 0)
            {
                throw new InvalidOperationException(
                    "Inga rum hittades för bokningen.");
            }

            DateTime checkInDate = DateTime.Now;

            foreach (var room in rooms)
            {
                if (room.ActualCheckInDate != null)
                {
                    throw new InvalidOperationException(
                        "Gästen har redan checkat in tidigare.");
                }

                if (checkInDate < room.PlannedCheckInDate.Date ||
                    checkInDate >= room.PlannedCheckOutDate)
                {
                    throw new InvalidOperationException(
                        "Incheckning kan inte göras för detta datum.");
                }

                string updateRoomSql = """
                    UPDATE Room
                    SET Status = TRUE
                    WHERE Id = @RoomId
                    AND Status = FALSE
                    """;

                int affectedRows = connection.Execute(
                    updateRoomSql,
                    new { RoomId = room.RoomId },
                    transaction);

                if (affectedRows == 0)
                {
                    throw new InvalidOperationException(
                        "Rummet är inte ledigt.");
                }

                string checkInSql = """
                    UPDATE RoomToBooking
                    SET ActualCheckInDate = @CheckInDate
                    WHERE BookingId = @BookingId
                    AND RoomId = @RoomId
                    """;

                connection.Execute(
                    checkInSql,
                    new
                    {
                        CheckInDate = checkInDate,
                        BookingId = bookingId,
                        RoomId = room.RoomId
                    },
                    transaction);
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void CheckOut(int bookingId)
    {
        using var connection = _database.CreateConnection();

        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            string bookingSql = """
                SELECT *
                FROM Booking
                WHERE Id = @BookingId
                FOR UPDATE
                """;

            var booking = connection.QueryFirstOrDefault<Booking>(
                bookingSql,
                new { BookingId = bookingId },
                transaction);

            if (booking == null)
            {
                throw new InvalidOperationException(
                    "Bokningen hittades inte.");
            }

            if (booking.Cancelled)
            {
                throw new InvalidOperationException(
                    "Bokningen är avbokad.");
            }

            string roomsSql = """
                SELECT *
                FROM RoomToBooking
                WHERE BookingId = @BookingId
                """;

            var rooms = connection.Query<RoomToBooking>(
                roomsSql,
                new { BookingId = bookingId },
                transaction).ToList();

            if (rooms.Count == 0)
            {
                throw new InvalidOperationException(
                    "Inga rum hittades för bokningen.");
            }

            DateTime checkOutDate = DateTime.Now;

            foreach (var room in rooms)
            {
                if (room.ActualCheckInDate == null)
                {
                    throw new InvalidOperationException(
                        "Gästen har inte checkat in.");
                }

                if (room.ActualCheckOutDate != null)
                {
                    throw new InvalidOperationException(
                        "Gästen har redan checkat ut.");
                }

                if (checkOutDate < room.ActualCheckInDate.Value)
                {
                    throw new InvalidOperationException(
                        "Utcheckning kan inte göras före incheckning.");
                }

                string checkOutSql = """
                    UPDATE RoomToBooking
                    SET ActualCheckOutDate = @CheckOutDate
                    WHERE BookingId = @BookingId
                    AND RoomId = @RoomId
                    """;

                connection.Execute(
                    checkOutSql,
                    new
                    {
                        CheckOutDate = checkOutDate,
                        BookingId = bookingId,
                        RoomId = room.RoomId
                    },
                    transaction);

                string updateRoomSql = """
                    UPDATE Room
                    SET Status = FALSE
                    WHERE Id = @RoomId
                    AND Status = TRUE
                    """;

                int affectedRows = connection.Execute(
                    updateRoomSql,
                    new { RoomId = room.RoomId },
                    transaction);

                if (affectedRows == 0)
                {
                    throw new InvalidOperationException(
                        "Rummet är inte registrerat som upptaget.");
                }
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public List<Booking> GetCompletedBookings()
    {
        using var connection = _database.CreateConnection();

        string sql = """
            SELECT *
            FROM Booking
            WHERE Cancelled = FALSE
            AND EXISTS (
                SELECT 1
                FROM RoomToBooking
                WHERE BookingId = Booking.Id
            )
            AND NOT EXISTS (
                SELECT 1
                FROM RoomToBooking
                WHERE BookingId = Booking.Id
                AND (
                    ActualCheckInDate IS NULL
                    OR ActualCheckOutDate IS NULL
                )
            )
            ORDER BY BookingCode
            """;

        return connection.Query<Booking>(sql).ToList();
    }

    public List<RoomToBooking> GetRoomsByBookingId(int bookingId)
    {
        using var connection = _database.CreateConnection();

        string sql = """
            SELECT *
            FROM RoomToBooking
            WHERE BookingId = @BookingId
            """;

        return connection.Query<RoomToBooking>(
            sql,
            new { BookingId = bookingId }).ToList();
    }
}