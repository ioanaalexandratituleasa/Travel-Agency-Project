using Travel_Agency_backend.Models;

namespace Travel_Agency_backend.Repositories.IRepositories
{
    public interface IBookingRepository
    {
        IEnumerable<Booking> GetAll();
        Booking GetById(int id);
        void Add(Booking booking);
        void Update(Booking booking);
        void Delete(int id);
        IEnumerable<Booking> GetByUserId(int userId);
    }
}
