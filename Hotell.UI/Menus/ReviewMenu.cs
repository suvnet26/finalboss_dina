using Hotell.Core.Interface;
using Hotell.Core.Models;

namespace Hotell.UI.Menus;

public class ReviewMenu
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IBookingRepository _bookingRepository;

    public ReviewMenu(
        IReviewRepository reviewRepository,
        IBookingRepository bookingRepository)
    {
        _reviewRepository = reviewRepository;
        _bookingRepository = bookingRepository;
    }

    public void Show()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("=== Hantera recensioner ===");
            Console.WriteLine("1. Visa alla recensioner");
            Console.WriteLine("2. Lägg till recension");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowReviews();
                    break;

                case "2":
                    AddReview();
                    break;

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Fel val, försök igen.");
                    break;
            }

            if (running)
            {
                Console.WriteLine("Tryck på Enter för att fortsätta.");
                Console.ReadLine();
            }
        }
    }

    private void ShowReviews()
    {
        var reviews = _reviewRepository.GetAllReviews();

        if (reviews.Count == 0)
        {
            Console.WriteLine("Inga recensioner hittades.");
            return;
        }

        foreach (var review in reviews)
        {
            Console.WriteLine(
                $"Id: {review.Id} | " +
                $"BokningsId: {review.BookingId} | " +
                $"Betyg: {review.Grade}/5 | " +
                $"Kommentar: {review.Comments}");
        }
    }

    private void AddReview()
    {
        Console.WriteLine("=== Lägg till recension ===");

        var bookings = _bookingRepository.GetCompletedBookings();

        if (bookings.Count == 0)
        {
            Console.WriteLine("Inga avslutade bokningar hittades.");
            return;
        }

        foreach (var booking in bookings)
        {
            Console.WriteLine(
                $"Id: {booking.Id} | " +
                $"Bokningskod: {booking.BookingCode}");
        }

        Console.Write("Ange bokningens Id: ");

        if (!int.TryParse(Console.ReadLine(), out int bookingId))
        {
            Console.WriteLine("Felaktigt Id.");
            return;
        }

        var selectedBooking = bookings.Find(
            b => b.Id == bookingId);

        if (selectedBooking == null)
        {
            Console.WriteLine("Bokningen är inte avslutad eller hittades inte.");
            return;
        }

        var existingReviews =
            _reviewRepository.GetReviewsByBookingId(bookingId);

        if (existingReviews.Count > 0)
        {
            Console.WriteLine("Bokningen har redan en recension.");
            return;
        }

        Console.Write("Ange betyg (1-5): ");

        if (!int.TryParse(Console.ReadLine(), out int grade)
            || grade < 1 || grade > 5)
        {
            Console.WriteLine("Betyget måste vara mellan 1 och 5.");
            return;
        }

        Console.Write("Ange kommentar: ");
        string? comments = Console.ReadLine();

        if (comments != null && comments.Length > 128)
        {
            Console.WriteLine("Kommentaren får innehålla högst 128 tecken.");
            return;
        }

        var review = new Review
        {
            BookingId = bookingId,
            Grade = grade,
            Comments = comments
        };

        try
        {
            _reviewRepository.AddReview(review);

            Console.WriteLine("Recensionen har lagts till.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Det gick inte att lägga till recensionen.");
            Console.WriteLine(ex.Message);
        }
    }
}