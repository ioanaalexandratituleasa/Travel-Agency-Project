using Microsoft.AspNetCore.Mvc.Rendering;
using Travel_Agency_backend.Models;
using Travel_Agency_backend.Repositories.IRepositories;
using Travel_Agency_backend.Services.IServices; 

namespace Travel_Agency_backend.Services
{
    public class DestinationService : IDestinationService
    {
        private readonly IDestinationRepository _repository;
        private readonly ICategoryRepository _categoryRepository;

        public DestinationService(IDestinationRepository repository, ICategoryRepository categoryRepository)
        {
            _repository = repository;
            _categoryRepository = categoryRepository;
        }

        public IEnumerable<Destination> GetAllDestinations(string searchTerm = null)
        {
            var query = _repository.GetAll().AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var searchLower = searchTerm.Trim().ToLower();

                query = query.Where(d =>
                    (d.Title != null && d.Title.ToLower().Contains(searchLower)) ||
                    (d.Description != null && d.Description.ToLower().Contains(searchLower))
                );
            }

            return query.ToList();
        }

        public Destination GetDestinationById(int id) => _repository.GetById(id);

        public void AddDestination(Destination destination) => _repository.Add(destination);

        public void UpdateDestination(Destination destination) => _repository.Update(destination);

        public void DeleteDestination(int id) => _repository.Delete(id);

        public SelectList GetCategoriesSelectList(int? selectedId = null)
        {
            var categories = _categoryRepository.GetAll();
            return new SelectList(categories, "ID", "Name", selectedId);
        }
    }
}