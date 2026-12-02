namespace Hotell.Core.Models;

public class Room
{
    public int Id { get; set;}
    public int RoomNumber { get; set;}
    public bool Status { get; set;}
    public decimal RoomPrice { get; set;}
    public int RoomTypeId { get; set;}
}