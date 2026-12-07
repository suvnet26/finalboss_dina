using Hotell.Core.Services;
using Xunit;

namespace Hotell.Tests;

public class BookingServiceTests
{
    [Fact]
    public void IsValidBookingDates_ReturnsFalse_WhenCheckOutIsBeforeCheckIn()
    {
        var service = new BookingService();

        DateTime checkIn = new DateTime(2026, 12, 10);
        DateTime checkOut = new DateTime(2026, 12, 8);

        bool result = service.IsValidBookingDates(checkIn, checkOut);

        Assert.False(result);
    }

    [Fact]
    public void CalculateTotalPrice_ReturnsCorrectPrice()
    {
        var service = new BookingService();

        DateTime checkIn = new DateTime(2026, 12, 10);
        DateTime checkOut = new DateTime(2026, 12, 13);

        decimal result = service.CalculateTotalPrice(500, checkIn, checkOut);

        Assert.Equal(1500m, result);
    }
}