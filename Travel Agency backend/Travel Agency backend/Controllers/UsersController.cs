using Microsoft.AspNetCore.Mvc;
using Travel_Agency_backend.Models;
using Travel_Agency_backend.Services.IServices;

namespace Travel_Agency_backend.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: Users
        public IActionResult Index()
        {
            var users = _userService.GetAllUsers();
            return View(users);
        }

        // GET: Users/Details/5
        public IActionResult Details(int id)
        {
            var user = _userService.GetUserById(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        // GET: Users/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User user)
        {
            ModelState.Remove("Bookings");
            ModelState.Remove("Wishlists");

            if (ModelState.IsValid)
            {
                _userService.CreateUser(user);
                return RedirectToAction(nameof(Index));
            }

            return View(user);
        }

        // GET: Users/Edit/5
        public IActionResult Edit(int id)
        {
            var user = _userService.GetUserById(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        // POST: Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, User user)
        {
            if (id != user.Id)
            {
                return NotFound();
            }

            ModelState.Remove("Bookings");
            ModelState.Remove("Wishlists");

            if (ModelState.IsValid)
            {
                _userService.UpdateUser(user);
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: Users/Delete/5
        public IActionResult Delete(int id)
        {
            var user = _userService.GetUserById(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _userService.DeleteUser(id);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // GET: /Register
        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        // POST: /Login
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _userService.GetAllUsers()
                .FirstOrDefault(u => u.Email == email && u.PasswordHash == password);

            if (user != null)
            {
                HttpContext.Session.SetString("IsLoggedIn", "true");
                HttpContext.Session.SetString("UserName", user.FirstName);

                return RedirectToAction("Catalog", "Destinations");
            }

            ModelState.AddModelError("", "Email sau parolă incorectă.");
            return View();
        }

        [HttpPost]
        public IActionResult SignUp(string FirstName, string LastName, string Email, string Password, string ConfirmPassword)
        {
            if (Password != ConfirmPassword)
            {
                ModelState.AddModelError("", "Parolele nu coincid!");
                return View();
            }
            var newUser = new User
            {
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                PasswordHash = Password, 
                Role = "User",
                Bookings = new List<Booking>(),
                Wishlists = new List<Wishlist>()
            };

            _userService.CreateUser(newUser);

            return RedirectToAction("Login");
        }

        // Ruta: /Users/ForceLogin
        public IActionResult ForceLogin()
        {
            HttpContext.Session.SetString("IsLoggedIn", "true");
            HttpContext.Session.SetString("UserName", "Reviewer Coleg");
            HttpContext.Session.SetString("UserEmail", "coleg@test.com");

            return RedirectToAction("Index", "Home");
        }

        // Ruta: /Users/ForceLogout
        public IActionResult ForceLogout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}