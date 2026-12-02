namespace Hotell.Core.Models;

public class Booking
{
    public int Id { get; set; }
    public string BookingCode { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public bool Paid { get; set; }
    public bool Cancelled { get; set; }
    public int CustomerId { get; set; }
    public int StaffId { get; set; }
}