using Microsoft.EntityFrameworkCore;
using Travel_Agency_backend.Data;
using Travel_Agency_backend.Models;
using Travel_Agency_backend.Repositories.IRepositories;

namespace Travel_Agency_backend.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ApplicationDbContext _context;

        public BookingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Booking> GetAll()
        {
            return _context.Bookings
                .Include(b => b.Destination)
                .Include(b => b.User)
                .ToList();
        }

        public Booking GetById(int id)
        {
            return _context.Bookings
                .Include(b => b.Destination)
                .Include(b => b.User)
                .FirstOrDefault(b => b.ID == id);
        }

        public void Add(Booking booking)
        {
            _context.Bookings.Add(booking);
            _context.SaveChanges();
        }

        public void Update(Booking booking)
        {
            _context.Bookings.Update(booking);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var booking = _context.Bookings.Find(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                _context.SaveChanges();
            }
        }

        public IEnumerable<Booking> GetByUserId(int userId)
        {
            return _context.Bookings
                .Where(b => b.UserID == userId)
                .Include(b => b.Destination)
                .Include(b => b.User) 
                .ToList();
        }
    }
}