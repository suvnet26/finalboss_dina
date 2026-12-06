using Hotell.Core.Models;

namespace Hotell.Core.Interface;

public interface IReviewRepository
{
    List<Review> GetAllReviews();

    List<Review> GetReviewsByBookingId(int bookingId);

    void AddReview(Review review);
}