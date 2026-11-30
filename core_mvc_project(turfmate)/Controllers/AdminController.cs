
using core_mvc_project_turfmate_.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace core_mvc_project_turfmate_.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
        public IActionResult ViewOwners()
        {
            Userdb db = new Userdb();

            List<Usercls> lst = db.viewownersfn();

            return View(lst);
        }

        public IActionResult ViewCustomers()
        {
            Userdb db = new Userdb();

            List<Usercls> lst = db.viewcustomersfn();

            return View(lst);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateUserStatus(int userid, bool isactive, string usertype)
        {
            Userdb db = new Userdb();

            db.updateuserstatusfn(userid, isactive);

            if (usertype == "Owner")
            {
                return RedirectToAction("ViewOwners");
            }
            else
            {
                return RedirectToAction("ViewCustomers");
            }

        }
    }

}
