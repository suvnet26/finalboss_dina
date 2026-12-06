using Hotell.Core.Models;

namespace Hotell.Core.Interface;

public interface IRoomRepository
{
    List<Room> GetAllRooms();

    Room? GetRoomById(int id);

    List<Room> GetAvailableRooms();

    List<Room> GetOccupiedRooms();

    void AddRoom(Room room);

    void UpdateRoom(Room room);

    void DeleteRoom(int id);
}