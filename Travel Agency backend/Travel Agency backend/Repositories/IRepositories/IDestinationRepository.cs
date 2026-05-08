using Travel_Agency_backend.Models;

namespace Travel_Agency_backend.Repositories.IRepositories
{
    public interface IDestinationRepository
    {
        IEnumerable<Destination> GetAll();
        Destination GetById(int id);
        void Add(Destination destination);
        void Update(Destination destination);
        void Delete(int id);
    }
}
