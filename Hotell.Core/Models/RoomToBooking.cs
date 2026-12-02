namespace Hotell.Core.Models;

public class RoomToBooking
{
    public DateTime PlannedCheckInDate { get; set; }
    public DateTime PlannedCheckOutDate { get; set; }
    public DateTime? ActualCheckInDate { get; set; }
    public DateTime? ActualCheckOutTime { get; set; }
    public int RoomId { get; set; }
    public int BookingId { get; set; }
}