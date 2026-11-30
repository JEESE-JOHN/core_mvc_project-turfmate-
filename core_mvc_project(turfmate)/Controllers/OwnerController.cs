
using core_mvc_project_turfmate_.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace core_mvc_project_turfmate_.Controllers
{
    [Authorize(Roles = "Owner")]
    public class OwnerController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
        [HttpGet]
        public IActionResult AddTurf()
        {
            return View();
        }
        public IActionResult MyTurfs()
        {
            int ownerid = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            );

            Turfdb db = new Turfdb();

            List<Turfcls> lst = db.viewownerturfsfn(ownerid);

            return View(lst);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddTurf(Turfcls obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    obj.OwnerId = Convert.ToInt32(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);

                    Turfdb db = new Turfdb();

                    int turfid = db.addturffn(obj);

                    if (turfid > 0)
                    {
                        if (obj.Images != null && obj.Images.Count > 0)
                        {
                            string folder = Path.Combine(
                                Directory.GetCurrentDirectory(),
                                "wwwroot",
                                "TurfImages"
                            );

                            if (!Directory.Exists(folder))
                            {
                                Directory.CreateDirectory(folder);
                            }

                            bool isprimary = true;

                            foreach (var image in obj.Images)
                            {
                                if (image.Length > 0)
                                {
                                    string filename = Guid.NewGuid().ToString() +
                                                      Path.GetExtension(image.FileName);

                                    string filepath = Path.Combine(folder, filename);

                                    using (var stream = new FileStream(filepath, FileMode.Create))
                                    {
                                        image.CopyTo(stream);
                                    }

                                    string imagepath = "/TurfImages/" + filename;

                                    db.addturfimagefn(turfid, imagepath, isprimary);

                                    isprimary = false;
                                }
                            }
                        }

                        TempData["Success"] = "Turf added successfully!";
                        return RedirectToAction("MyTurfs");
                    }

                    ModelState.AddModelError("", "Unable to add turf.");
                }
                catch
                {
                    ModelState.AddModelError("", "Something went wrong while adding the turf.");
                }
            }

            return View(obj);
        }
        [HttpGet]
        public IActionResult EditTurf(int id)
        {
            int ownerid = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            );

            Turfdb db = new Turfdb();
            Turfcls obj = db.viewturfbyidfn(id, ownerid);

            if (obj == null)
            {
                return NotFound();
            }

            return View(obj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditTurf(Turfcls obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    obj.OwnerId = Convert.ToInt32(
                        User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                    );

                    Turfdb db = new Turfdb();
                    db.updateturffn(obj);

                    TempData["Success"] = "Turf updated successfully!";
                    return RedirectToAction("MyTurfs");
                }
                catch
                {
                    ModelState.AddModelError("", "Something went wrong while updating the turf.");
                }
            }

            return View(obj);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteTurf(int id)
        {
            int ownerid = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            );

            try
            {
                Turfdb db = new Turfdb();
                db.deleteturffn(id, ownerid);

                TempData["Success"] = "Turf deleted successfully!";
            }
            catch
            {
                TempData["Error"] = "Unable to delete turf. Please try again.";
            }

            return RedirectToAction("MyTurfs");
        }
        public IActionResult BookingRequests()
        {
            int ownerid = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            );

            Turfdb db = new Turfdb();

            List<Bookingcls> lst = db.viewownerbookingsfn(ownerid);

            return View(lst);
        }
        [HttpGet]
        public IActionResult ManageAvailability()
        {
            Turfdb db = new Turfdb();

            int ownerid = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            );

            List<Turfcls> lst = db.viewownerturfsfn(ownerid);

            return View(lst);
        }
        [HttpGet]
        public IActionResult AddAvailability(int id)
        {
            int ownerid = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            );

            Turfdb db = new Turfdb();

            Turfcls? turf = db.viewturfbyidfn(id, ownerid);

            if (turf == null)
            {
                return NotFound();
            }

            Availabilitycls obj = new Availabilitycls();

            obj.TurfId = turf.TurfId;

            return View(obj);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddAvailability(Availabilitycls obj)
        {
            int ownerid = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            );

            Turfdb db = new Turfdb();

            // Check whether the turf belongs to this owner
            Turfcls? turf = db.viewturfbyidfn(obj.TurfId, ownerid);

            if (turf == null)
            {
                return NotFound();
            }

            // Validate timings
            if (obj.EndTime <= obj.StartTime)
            {
                ModelState.AddModelError("", "End time must be after start time.");
            }

            if (!ModelState.IsValid)
            {
                return View(obj);
            }

            // Save availability
            db.addavailabilityfn(obj);

            return RedirectToAction("ManageAvailability");
        }
        [HttpGet]
        public IActionResult ViewAvailability(int id)
        {
            int ownerid = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            );

            Turfdb db = new Turfdb();

            Turfcls? turf = db.viewturfbyidfn(id, ownerid);

            if (turf == null)
            {
                return NotFound();
            }

            List<Availabilitycls> lst = db.viewavailabilityfn(id);

            ViewBag.TurfName = turf.TurfName;

            return View(lst);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateBookingStatus(int bookingid, string bookingstatus)
        {
            int ownerid = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            );

            if (bookingstatus != "Accepted" &&
                bookingstatus != "Rejected" &&
                bookingstatus != "Completed")
            {
                return BadRequest();
            }

            Turfdb db = new Turfdb();

            db.updatebookingstatusfn(bookingid, ownerid, bookingstatus);

            return RedirectToAction("BookingRequests");
        }
        [HttpGet]
        public IActionResult CustomerReviews()
        {
            int ownerid = Convert.ToInt32(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            );

            Turfdb db = new Turfdb();

            List<Reviewcls> lst = db.viewownerreviewsfn(ownerid);

            return View(lst);
        }

    }
}
