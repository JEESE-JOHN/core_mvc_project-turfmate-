
using core_mvc_project_turfmate_.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace core_mvc_project_turfmate_.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CustomerController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
        public IActionResult BrowseTurfs()
        {
            Turfdb db = new Turfdb();

            List<Turfcls> lst = db.viewallturfsfn();

            return View(lst);
        }
        public IActionResult TurfDetails(int id)
        {
            Turfdb db = new Turfdb();

            TurfDetailscls? obj = db.viewturfdetaillfn(id);

            if (obj == null)
            {
                return NotFound();
            }

            return View(obj);
        }
        public IActionResult BookTurf(int id)
        {
            Turfdb db = new Turfdb();

            TurfDetailscls? turf = db.viewturfdetaillfn(id);

            if (turf == null)
            {
                return NotFound();
            }

            Bookingcls obj = new Bookingcls();

            obj.TurfId = turf.TurfId;
            obj.TurfName = turf.TurfName;
            obj.PricePerHour = turf.PricePerHour;

            return View(obj);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BookTurf(Bookingcls obj)
        {
            Turfdb db = new Turfdb();

            // Get logged-in customer ID
            int customerid = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            );

            // Get turf details
            TurfDetailscls? turf = db.viewturfdetaillfn(obj.TurfId);

            if (turf == null)
            {
                return NotFound();
            }

            // Validate booking date
            if (obj.BookingDate.Date < DateTime.Today)
            {
                ModelState.AddModelError("", "Please select a valid booking date.");
            }

            // Validate time
            if (obj.EndTime <= obj.StartTime)
            {
                ModelState.AddModelError("", "End time must be after start time.");
            }

            // Check availability
            int dayOfWeek = (int)obj.BookingDate.DayOfWeek + 1;

            List<Availabilitycls> availability =
                db.viewavailabilityfn(obj.TurfId);

            var available = availability.FirstOrDefault(a =>
                a.DayOfWeek == dayOfWeek &&
                a.IsAvailable &&
                obj.StartTime >= a.StartTime &&
                obj.EndTime <= a.EndTime
            );

            if (available == null)
            {
                ModelState.AddModelError("", "Turf is not available during the selected time.");
            }
            else if (obj.EndTime > obj.StartTime)
            {
                double duration = (obj.EndTime - obj.StartTime).TotalMinutes;
                double offset = (obj.StartTime - available.StartTime).TotalMinutes;

                if (duration % available.SlotDuration != 0 ||
                    offset % available.SlotDuration != 0)
                {
                    ModelState.AddModelError("", "Please select a valid time slot.");
                }
            }

            // Check blocked dates
            List<BlockedDatecls> blocked =
                db.viewblockeddatesfn(obj.TurfId);

            if (blocked.Any(b => b.BlockDate.Date == obj.BookingDate.Date))
            {
                ModelState.AddModelError("", "This date is blocked by the turf owner.");
            }

            // Check overlapping bookings
            if (obj.EndTime > obj.StartTime &&
                db.checkbookingoverlapfn(
                    obj.TurfId,
                    obj.BookingDate,
                    obj.StartTime,
                    obj.EndTime))
            {
                ModelState.AddModelError("", "This time slot is already booked.");
            }

            // If validation fails, return to booking page
            if (!ModelState.IsValid)
            {
                obj.TurfName = turf.TurfName;
                obj.PricePerHour = turf.PricePerHour;

                return View(obj);
            }

            // Calculate total amount on the server
            double hours = (obj.EndTime - obj.StartTime).TotalHours;
            obj.TotalAmount = turf.PricePerHour * (decimal)hours;

            // Insert booking
            db.addbookingfn(obj, customerid);

            return RedirectToAction("MyBookings");
        }
        public IActionResult MyBookings()
        {
            int customerid = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            );

            Turfdb db = new Turfdb();

            List<Bookingcls> lst = db.viewcustomerbookingsfn(customerid);

            return View(lst);
        }
        [HttpGet]
        public IActionResult WriteReview()
        {
            int customerid = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            );

            Turfdb db = new Turfdb();

            List<Reviewcls> lst = db.viewbookingsforreviewfn(customerid);

            return View(lst);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult WriteReview(Reviewcls obj)
        {
            int customerid = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            );

            obj.CustomerId = customerid;

            if (!ModelState.IsValid)
            {
                return RedirectToAction("WriteReview");
            }

            Turfdb db = new Turfdb();

            db.addreviewfn(obj);

            return RedirectToAction("WriteReview");
        }
    }

}
