using Travel_Agency_backend.Data;
using Travel_Agency_backend.Models;
using Travel_Agency_backend.Repositories.IRepositories;

namespace Travel_Agency_backend.Repositories
{
    public class DestinationRepository : IDestinationRepository
    {
        private readonly ApplicationDbContext _context;

        public DestinationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Destination> GetAll() => _context.Destinations.ToList();

        public Destination GetById(int id) => _context.Destinations.Find(id);

        public void Add(Destination destination) { _context.Destinations.Add(destination); _context.SaveChanges(); }

        public void Update(Destination destination) { _context.Destinations.Update(destination); _context.SaveChanges(); }

        public void Delete(int id)
        {
            var dest = _context.Destinations.Find(id);
            if (dest != null) { _context.Destinations.Remove(dest); _context.SaveChanges(); }
        }
    }
}
