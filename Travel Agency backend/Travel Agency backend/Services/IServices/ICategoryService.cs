using Travel_Agency_backend.Models;
using Travel_Agency_backend.Repositories.IRepositories;

namespace Travel_Agency_backend.Services.IServices
{
    public interface ICategoryService
    {
        IEnumerable<Categories> GetAllCategories();
        Categories GetCategoryById(int id);
        void CreateCategory(Categories category);
        void UpdateCategory(Categories category);
        void DeleteCategory(int id);
    }
}