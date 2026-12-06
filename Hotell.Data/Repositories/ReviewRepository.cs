using Dapper;
using Hotell.Core.Models;
using Hotell.Core.Interface;
using Hotell.Data.Database;

namespace Hotell.Data.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly DatabaseConnection _database;

    public ReviewRepository(DatabaseConnection database)
    {
        _database = database;
    }

    public List<Review> GetAllReviews()
    {
        using var connection = _database.CreateConnection();

        string sql = "SELECT * FROM Review ORDER BY Grade DESC";

        return connection.Query<Review>(sql).ToList();
    }

    public List<Review> GetReviewsByBookingId(int bookingId)
    {
        using var connection = _database.CreateConnection();

        string sql = "SELECT * FROM Review WHERE BookingId = @BookingId";

        return connection.Query<Review>(sql, new { BookingId = bookingId }).ToList();
    }

    public void AddReview(Review review)
    {
        using var connection = _database.CreateConnection();

        string sql = """
            INSERT INTO Review (Comments, Grade, BookingId)
            VALUES (@Comments, @Grade, @BookingId)
            """;

        connection.Execute(sql, review);
    }
}