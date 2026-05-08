using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Travel_Agency_backend.Data;
using Travel_Agency_backend.Models;
using Travel_Agency_backend.Services.IServices;

namespace Travel_Agency_backend.Controllers
{
    namespace Travel_Agency_backend.Controllers
    {
        public class CategoriesController : Controller
        {
            private readonly ICategoryService _categoryService;

            public CategoriesController(ICategoryService categoryService)
            {
                _categoryService = categoryService;
            }

            // GET: Categories
            public IActionResult Index()
            {
                var categories = _categoryService.GetAllCategories();
                return View(categories);
            }

            // GET: Categories/Details/5
            public IActionResult Details(int id)
            {
                var category = _categoryService.GetCategoryById(id);
                if (category == null) return NotFound();

                return View(category);
            }

            // GET: Categories/Create
            public IActionResult Create() => View();

            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Create(Categories category)
            {
                if (ModelState.IsValid)
                {
                    _categoryService.CreateCategory(category);
                    return RedirectToAction(nameof(Index));
                }
                return View(category);
            }

            // GET: Categories/Edit/5
            public IActionResult Edit(int id)
            {
                var category = _categoryService.GetCategoryById(id);
                if (category == null) return NotFound();

                return View(category);
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Edit(int id, Categories category)
            {
                if (id != category.ID) return NotFound();

                if (ModelState.IsValid)
                {
                    _categoryService.UpdateCategory(category);
                    return RedirectToAction(nameof(Index));
                }
                return View(category);
            }

            // GET: Categories/Delete/5
            public IActionResult Delete(int id)
            {
                var category = _categoryService.GetCategoryById(id);
                if (category == null) return NotFound();

                return View(category);
            }

            [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            public IActionResult DeleteConfirmed(int id)
            {
                _categoryService.DeleteCategory(id);
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
