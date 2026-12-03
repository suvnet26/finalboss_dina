using Hotell.Core.Models;

namespace Hotell.Core.Interface;

public interface IServiceBookingRepository
{
    List<ServiceBooking> GetAllServiceBookings();
    List<ServiceBooking> GetServiceBookingsByBookingId(int bookingId);
    void AddServiceBooking(ServiceBooking serviceBooking);
    void CancelServiceBooking(int id);
}