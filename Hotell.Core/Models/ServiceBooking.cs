namespace Hotell.Core.Models;

public class ServiceBooking
{
    
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int ServiceId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool Cancelled { get; set; }
}