using Hotell.Core.Models;

namespace Hotell.Core.Interface;

public interface IStaffRepository
{
    List<Staff> GetAllStaff();
    Staff? GetStaffById(int id);

}