using Travel_Agency_backend.Models;

namespace Travel_Agency_backend.Services.IServices
{
        public interface IBookingService
        {
            IEnumerable<Booking> GetAllBookings();
            Booking GetBookingDetails(int id);
            void CreateBooking(Booking booking);
            void CancelBooking(int id);
            void UpdateBooking(Booking booking);
            IEnumerable<Destination> GetAvailableDestinations();
        }
}
