using Hotell.Core.Models;

namespace Hotell.Core.Interface;

public interface IRoomTypeRepository
{
    List<RoomType> GetAllRoomTypes();
    RoomType? GetRoomTypeById(int id);
}