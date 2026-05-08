using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Travel_Agency_backend.Models;
using Travel_Agency_backend.Services.IServices;

namespace Travel_Agency_backend.Controllers
{
    public class HomeController : Controller
    {
        private readonly IDestinationService _destinationService;

        public HomeController(IDestinationService destinationService)
        {
            _destinationService = destinationService;
        }

        public IActionResult Index()
        {
            var allDestinations = _destinationService.GetAllDestinations();
            var mainDestinations = allDestinations
                .Where(d => !string.IsNullOrEmpty(d.DestPath))
                .ToList();

            return View(mainDestinations);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}