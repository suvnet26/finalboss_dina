using Hotell.Core.Models;

namespace Hotell.Core.Interface;

public interface IServiceRepository
{
    List<Service> GetAllServices();
    Service? GetServiceById(int id);
}