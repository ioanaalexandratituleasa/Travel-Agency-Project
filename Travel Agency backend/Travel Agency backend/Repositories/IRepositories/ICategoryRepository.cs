using Travel_Agency_backend.Models;

namespace Travel_Agency_backend.Repositories.IRepositories
{
    public interface ICategoryRepository
    {
        IEnumerable<Categories> GetAll();
        Categories GetById(int id);
        void Add(Categories category);
        void Update(Categories category);
        void Delete(int id);
    }
}