using Travel_Agency_backend.Models;
using Travel_Agency_backend.Repositories.IRepositories;
using Travel_Agency_backend.Services.IServices;

namespace Travel_Agency_backend.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;

        public CategoryService(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<Categories> GetAllCategories() => _repo.GetAll();

        public Categories GetCategoryById(int id) => _repo.GetById(id);

        public void CreateCategory(Categories category)
        {
            _repo.Add(category);
        }

        public void UpdateCategory(Categories category) => _repo.Update(category);

        public void DeleteCategory(int id) => _repo.Delete(id);
    }
}