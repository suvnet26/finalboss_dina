using Hotell.Core.Models;

namespace Hotell.Core.Interface;

public interface IBookingRepository
{
    List<Booking> GetAllBookings();

    Booking? GetBookingById(int id);

    List<Room> GetAvailableRooms(
        DateTime checkIn, DateTime checkOut);

    void AddBooking(
        Booking booking, List<RoomToBooking> rooms);

    void UpdateBooking(Booking booking);

    void CancelBooking(int id);

    void CheckIn(int bookingId);

    void CheckOut(int bookingId);

    List<Booking> GetCompletedBookings();

    List<RoomToBooking> GetRoomsByBookingId(int bookingId);
}