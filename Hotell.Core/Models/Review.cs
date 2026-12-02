namespace Hotell.Core.Models;

public class Review
{
    public int Id { get; set; }
    public string? Comment { get; set; }
    public int Grade { get; set; }
    public int BookingId { get; set; }
}