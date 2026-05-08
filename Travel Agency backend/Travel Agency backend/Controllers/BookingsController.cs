using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Travel_Agency_backend.Models;
using Travel_Agency_backend.Services.IServices;

namespace Travel_Agency_backend.Controllers
{
    public class BookingsController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IDestinationService _destinationService;
        private readonly IUserService _userService; 

        public BookingsController(
            IBookingService bookingService,
            IDestinationService destinationService,
            IUserService userService)
        {
            _bookingService = bookingService;
            _destinationService = destinationService;
            _userService = userService;
        }

        // GET: Bookings
        public IActionResult Index()
        {
            var bookings = _bookingService.GetAllBookings();
            return View(bookings);
        }

        // GET: Bookings/Details/5
        public IActionResult Details(int id)
        {
            var booking = _bookingService.GetBookingDetails(id);
            if (booking == null) return NotFound();

            return View(booking);
        }

        // GET: Bookings/Create
        [HttpGet]
        public IActionResult Create()
        {
            var destinations = _destinationService.GetAllDestinations();
            ViewBag.DestinationID = new SelectList(destinations, "Id", "Title");

            var users = _userService.GetAllUsers();
            ViewBag.UserID = new SelectList(users, "Id", "LastName");

            return View();
        }

        // POST: Bookings/Create
        [HttpPost]
        public IActionResult CreateBooking(int DestinationId, DateTime TravelDate, int NumberOfGuests)
        {
            var destination = _destinationService.GetDestinationById(DestinationId);
            var newBooking = new Booking
            {
                DestinationID = DestinationId,
                TravelDate = TravelDate,
                NumberOfGuests = NumberOfGuests,
                BookingDate = DateTime.Now,
                TotalPrice = (decimal)(destination.PricePerPerson * NumberOfGuests),
                UserID = 1, 
                Status = "Confirmed"
            };
            _bookingService.CreateBooking(newBooking);

            return RedirectToAction("Details", new { id = newBooking.ID });
        }
        public IActionResult Edit(int id)
        {
            var booking = _bookingService.GetBookingDetails(id);
            if (booking == null)
            {
                return NotFound();
            }

            ViewBag.DestinationID = new SelectList(_destinationService.GetAllDestinations(), "Id", "Title", booking.DestinationID);
            ViewBag.UserID = new SelectList(_userService.GetAllUsers(), "Id", "LastName", booking.UserID);

            return View(booking);
        }

        // POST: Bookings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Booking booking)
        {
            if (id != booking.ID)
            {
                return NotFound();
            }

            ModelState.Remove("User");
            ModelState.Remove("Destination");

            if (ModelState.IsValid)
            {
                _bookingService.UpdateBooking(booking);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.DestinationID = new SelectList(_destinationService.GetAllDestinations(), "Id", "Title", booking.DestinationID);
            ViewBag.UserID = new SelectList(_userService.GetAllUsers(), "Id", "LastName", booking.UserID);

            return View(booking);
        }
        // GET: Bookings/Delete/5
        public IActionResult Delete(int id)
        {
            var booking = _bookingService.GetBookingDetails(id);
            if (booking == null) return NotFound();

            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _bookingService.CancelBooking(id);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult MyCart()
        {
            var user = _userService.GetAllUsers().FirstOrDefault();
            if (user == null) return RedirectToAction("Index", "Home");

            var cartItems = _bookingService.GetAllBookings()
                .Where(b => b.UserID == user.Id && b.Status == "InCart")
                .ToList();

            return View(cartItems);
        }

        // Metodă pentru "Book Now" din pagina de detalii a destinației
        [HttpPost]
        public IActionResult AddToCart(int destinationId, int quantity, DateTime travelDate)
        {
            var user = _userService.GetAllUsers().FirstOrDefault();
            if (user == null) return RedirectToAction("Create", "Users");

            var destination = _destinationService.GetDestinationById(destinationId);

            var booking = new Booking
            {
                DestinationID = destinationId,
                UserID = user.Id,
                NumberOfGuests = quantity,
                BookingDate = DateTime.Now,
                TravelDate = travelDate, 
                Status = "InCart",
                TotalPrice = (destination?.PricePerPerson ?? 0) * quantity
            };

            _bookingService.CreateBooking(booking);

            return RedirectToAction("MyCart");
        }
        [HttpPost]
        public IActionResult UpdateQuantity(int bookingId, int newCount)
        {
            var booking = _bookingService.GetBookingDetails(bookingId);
            if (booking != null)
            {
                booking.NumberOfGuests = newCount;
                _bookingService.UpdateBooking(booking);
            }
            return RedirectToAction("MyCart");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int id)
        {
            _bookingService.CancelBooking(id);
            return RedirectToAction("MyCart");
        }

        [HttpPost]
        public IActionResult Checkout()
        {
            var user = _userService.GetAllUsers().FirstOrDefault();
            if (user == null) return RedirectToAction("Index", "Home");

            var cartItems = _bookingService.GetAllBookings()
                .Where(b => b.UserID == user.Id && b.Status == "InCart")
                .ToList();

            if (!cartItems.Any())
            {
                return RedirectToAction("MyCart");
            }

            int lastBookingId = 0;

            foreach (var item in cartItems)
            {
                item.Status = "Confirmed";
                _bookingService.UpdateBooking(item);
                lastBookingId = item.ID;
            }
            return RedirectToAction("Details", new { id = lastBookingId });
        }

        [HttpPost] 
        public IActionResult UpdateTravelDate(int bookingId, DateTime newDate)
        {
            var booking = _bookingService.GetBookingDetails(bookingId);
            if (booking == null) return NotFound();
            if (newDate < DateTime.Today) return RedirectToAction("Details", new { id = bookingId });

            booking.TravelDate = newDate;
            _bookingService.UpdateBooking(booking);

            return RedirectToAction("Details", new { id = bookingId });
        }

        [HttpPost]
        public IActionResult ConfirmPayment(int bookingId)
        {
            var booking = _bookingService.GetBookingDetails(bookingId);

            if (booking != null)
            {
                booking.Status = "Confirmed";
                _bookingService.UpdateBooking(booking);

                return RedirectToAction("MyPurchases");
            }

            return RedirectToAction("Index", "Home");
        }

        public IActionResult MyPurchases()
        {
            var user = _userService.GetAllUsers().FirstOrDefault();
            if (user == null) return RedirectToAction("Index", "Home");

            var purchases = _bookingService.GetAllBookings()
                .Where(b => b.UserID == user.Id && b.Status == "Confirmed")
                .ToList();

            return View(purchases);
        }
    }
}