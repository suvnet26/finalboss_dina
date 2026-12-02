namespace Hotell.Core.Models;

public class RoomType
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Capacity { get; set; }
    public string? Description { get; set;}
}