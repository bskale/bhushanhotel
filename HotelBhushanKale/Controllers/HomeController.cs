using Microsoft.AspNetCore.Mvc;
using HotelBhushanKale.Models;

namespace HotelBhushanKale.Controllers
{
    public class HomeController : Controller
    {
        private static readonly List<Room> Rooms = new()
        {
            new Room
            {
                Id = 1,
                Name = "Deluxe Suite",
                Description = "Spacious room with king-size bed, city view balcony, high-speed Wi-Fi, and complimentary breakfast.",
                PricePerNight = 3500,
                Badge = "Popular",
                ImageUrl = "https://images.unsplash.com/photo-1611892440504-42a792e24d32?auto=format&fit=crop&w=900&q=80"
            },
            new Room
            {
                Id = 2,
                Name = "Executive Family Room",
                Description = "Ideal for families featuring two queen beds, lounge seating, smart TV, and 24/7 room service.",
                PricePerNight = 4800,
                Badge = "Family Choice",
                ImageUrl = "https://images.unsplash.com/photo-1590490360182-c33d57733427?auto=format&fit=crop&w=900&q=80"
            },
            new Room
            {
                Id = 3,
                Name = "Royal Heritage Suite",
                Description = "Our signature luxury suite with private dining area, marble bathroom, rain shower, and VIP concierge.",
                PricePerNight = 7500,
                Badge = "Signature",
                ImageUrl = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?auto=format&fit=crop&w=900&q=80"
            }
        };

        public IActionResult Index()
        {
            return View(Rooms);
        }

        [HttpPost]
        public IActionResult Book(BookingRequest booking)
        {
            if (string.IsNullOrWhiteSpace(booking.GuestName) || string.IsNullOrWhiteSpace(booking.Phone))
            {
                TempData["Error"] = "Please enter your name and phone number to complete the booking request.";
                return RedirectToAction("Index", null, "booking");
            }

            TempData["Success"] = $"Thank you, {booking.GuestName}! Your request for {booking.RoomType} ({booking.CheckIn:dd MMM} – {booking.CheckOut:dd MMM}) has been received. Our team will call {booking.Phone} shortly.";
            return RedirectToAction("Index", null, "booking");
        }
    }
}