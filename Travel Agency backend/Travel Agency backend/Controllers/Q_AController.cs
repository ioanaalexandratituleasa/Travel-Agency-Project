using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Travel_Agency_backend.Data;
using Travel_Agency_backend.Models;

namespace Travel_Agency_backend.Controllers
{
    public class Q_AController : Controller
    {
        private readonly ApplicationDbContext _context;

        public Q_AController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Q_A
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Q_As.Include(q => q.Destination).Include(q => q.User);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Q_A/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var q_A = await _context.Q_As
                .Include(q => q.Destination)
                .Include(q => q.User)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (q_A == null)
            {
                return NotFound();
            }

            return View(q_A);
        }

        // GET: Q_A/Create
        public IActionResult Create()
        {
            ViewData["DestinationID"] = new SelectList(_context.Destinations, "Id", "Title");
            ViewData["UserID"] = new SelectList(_context.Users, "Id", "Email");
            return View();
        }

        // POST: Q_A/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,UserID,DestinationID,QuestionText,AnswerText,IsPublic,CreatedAt")] Q_A q_A)
        {
            if (ModelState.IsValid)
            {
                _context.Add(q_A);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DestinationID"] = new SelectList(_context.Destinations, "Id", "Title", q_A.DestinationID);
            ViewData["UserID"] = new SelectList(_context.Users, "Id", "Email", q_A.UserID);
            return View(q_A);
        }

        // GET: Q_A/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var q_A = await _context.Q_As.FindAsync(id);
            if (q_A == null)
            {
                return NotFound();
            }
            ViewData["DestinationID"] = new SelectList(_context.Destinations, "Id", "Title", q_A.DestinationID);
            ViewData["UserID"] = new SelectList(_context.Users, "Id", "Email", q_A.UserID);
            return View(q_A);
        }

        // POST: Q_A/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,UserID,DestinationID,QuestionText,AnswerText,IsPublic,CreatedAt")] Q_A q_A)
        {
            if (id != q_A.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(q_A);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Q_AExists(q_A.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["DestinationID"] = new SelectList(_context.Destinations, "Id", "Title", q_A.DestinationID);
            ViewData["UserID"] = new SelectList(_context.Users, "Id", "Email", q_A.UserID);
            return View(q_A);
        }

        // GET: Q_A/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var q_A = await _context.Q_As
                .Include(q => q.Destination)
                .Include(q => q.User)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (q_A == null)
            {
                return NotFound();
            }

            return View(q_A);
        }

        // POST: Q_A/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var q_A = await _context.Q_As.FindAsync(id);
            if (q_A != null)
            {
                _context.Q_As.Remove(q_A);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Q_AExists(int id)
        {
            return _context.Q_As.Any(e => e.ID == id);
        }
    }
}
