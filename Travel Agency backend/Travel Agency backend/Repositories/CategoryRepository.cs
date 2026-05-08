using Travel_Agency_backend.Data;
using Travel_Agency_backend.Models;
using Travel_Agency_backend.Repositories.IRepositories;
namespace Travel_Agency_backend.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;
        public CategoryRepository(ApplicationDbContext context) => _context = context;

        public IEnumerable<Categories> GetAll() => _context.Categories.ToList();
        public void Add(Categories category) { _context.Categories.Add(category); _context.SaveChanges(); }

        public Categories GetById(int id)
        {
            return _context.Categories.FirstOrDefault(c => c.ID == id);
        }

        public void Update(Categories category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
        }
    }
}