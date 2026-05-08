using Microsoft.AspNetCore.Mvc.Rendering;
using Travel_Agency_backend.Models;

namespace Travel_Agency_backend.Services.IServices
{
    public interface IDestinationService
    {
        IEnumerable<Destination> GetAllDestinations(string searchTerm = null);
        Destination GetDestinationById(int id);
        void AddDestination(Destination destination);
        void UpdateDestination(Destination destination);
        void DeleteDestination(int id);
       SelectList GetCategoriesSelectList(int? selectedId = null); 
    }


}
