using Microsoft.EntityFrameworkCore;
using Travel_Agency_backend.Models;
using Travel_Agency_backend.Repositories.IRepositories;
using Travel_Agency_backend.Services.IServices;

namespace Travel_Agency_backend.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepo;
        private readonly IDestinationRepository _destRepo;

        public BookingService(IBookingRepository bookingRepo, IDestinationRepository destRepo)
        {
            _bookingRepo = bookingRepo;
            _destRepo = destRepo;
        }
        public IEnumerable<Booking> GetAllBookings()
        {
            return _bookingRepo.GetAll()
                .AsQueryable()
                .Include(b => b.Destination)
                .Include(b => b.User)
                .ToList();
        }

        public Booking GetBookingDetails(int id)
        {
            return _bookingRepo.GetAll()
                .AsQueryable()
                .Include(b => b.Destination)
                .Include(b => b.User)
                .FirstOrDefault(b => b.ID == id);
        }

        public void CreateBooking(Booking booking)
        {
            var destination = _destRepo.GetById(booking.DestinationID);

            if (destination != null)
            {
                booking.TotalPrice = (decimal)(destination.PricePerPerson * booking.NumberOfGuests);
            }

            booking.BookingDate = DateTime.Now;
            _bookingRepo.Add(booking);
        }

        public void CancelBooking(int id) => _bookingRepo.Delete(id);

        public void UpdateBooking(Booking booking)
        {
            var existingBooking = _bookingRepo.GetById(booking.ID);
            if (existingBooking != null)
            {
                existingBooking.TravelDate = booking.TravelDate; 
                existingBooking.Status = booking.Status;
                existingBooking.NumberOfGuests = booking.NumberOfGuests;

                var destination = _destRepo.GetById(existingBooking.DestinationID);
                if (destination != null)
                {
                    existingBooking.TotalPrice = (decimal)(destination.PricePerPerson * existingBooking.NumberOfGuests);
                }

                _bookingRepo.Update(existingBooking);
            }
        }

        public IEnumerable<Destination> GetAvailableDestinations() => _destRepo.GetAll();
    }
}