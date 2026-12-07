namespace Hotell.Core.Services;

public class BookingService
{
    public bool IsValidBookingDates(DateTime checkIn, DateTime checkOut)
    {
        return checkOut > checkIn;
    }

    public decimal CalculateTotalPrice(decimal roomPrice, DateTime checkIn, DateTime checkOut)
    {
        int nights = (checkOut.Date - checkIn.Date).Days;

        return roomPrice * nights;
    }
}