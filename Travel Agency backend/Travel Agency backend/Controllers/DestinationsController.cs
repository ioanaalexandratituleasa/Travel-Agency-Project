using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Travel_Agency_backend.Data;
using Travel_Agency_backend.Models;
using Travel_Agency_backend.Services;
using Travel_Agency_backend.Services.IServices;

namespace Travel_Agency_backend.Controllers
{
    public class DestinationsController : Controller
    {
        private readonly IDestinationService _service;

        public DestinationsController(IDestinationService service)
        {
            _service = service;
        }

        // GET: Destinations 
        public IActionResult Index()
        {
            var allDestinations = _service.GetAllDestinations();
            return View(allDestinations);
        }

        // GET: Destinations/Details/5
        public IActionResult Details(int id)
        {
            var destination = _service.GetDestinationById(id);

            ViewBag.IsUserLogged = !string.IsNullOrEmpty(HttpContext.Session.GetString("IsLoggedIn"));

            return View(destination);
        }

        // GET: Destinations/Create
        public IActionResult Create()
        {
            ViewBag.CategoryID = _service.GetCategoriesSelectList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Destination destination)
        {
            if (ModelState.IsValid)
            {
                _service.AddDestination(destination);
                return RedirectToAction(nameof(Index));
            }
            return View(destination);
        }

        // GET: Destinations/Edit/5
        public IActionResult Edit(int id)
        {
            var destination = _service.GetDestinationById(id);
            if (destination == null) return NotFound();

            ViewBag.CategoryID = _service.GetCategoriesSelectList();
            return View(destination);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Destination destination)
        {
            if (ModelState.IsValid)
            {
                _service.UpdateDestination(destination);
                return RedirectToAction(nameof(Index));
            }
            return View(destination);
        }

        // GET: Destinations/Delete/5
        public IActionResult Delete(int id)
        {
            var destination = _service.GetDestinationById(id);
            if (destination == null) return NotFound();
            return View(destination);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.DeleteDestination(id);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Catalog(string search)
        {
            var destinations = _service.GetAllDestinations(search);
            return View(destinations);
        }

        public IActionResult Explore(string search)
        {
            if (string.IsNullOrEmpty(search)) return RedirectToAction("Index", "Home");

            var allDestinations = _service.GetAllDestinations();
            var dest = allDestinations.FirstOrDefault(d =>
                d.Title.Trim().Contains(search.Trim(), StringComparison.OrdinalIgnoreCase));

            if (dest != null)
            {
                return RedirectToAction("Details", new { id = dest.Id });
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
