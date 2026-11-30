
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using core_mvc_project_turfmate_.Models;

namespace core_mvc_project_turfmate_.Controllers
{
    public class AccountController : Controller
    {
        Userdb db = new Userdb();

        // GET: Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Usercls obj)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(obj.Name) ||
                    string.IsNullOrWhiteSpace(obj.Email) ||
                    string.IsNullOrWhiteSpace(obj.Phone) ||
                    string.IsNullOrWhiteSpace(obj.Username) ||
                    string.IsNullOrWhiteSpace(obj.Password))
                {
                    ViewBag.msg = "Please fill all fields";
                    return View(obj);
                }

                if (obj.UserType != "Owner" &&
                    obj.UserType != "Customer")
                {
                    ViewBag.msg = "Invalid User Type";
                    return View(obj);
                }

                string result = db.registerfn(obj);

                if (result == "Registered Successfully")
                {
                    TempData["msg"] = result;
                    return RedirectToAction("Login");
                }

                ViewBag.msg = result;
                return View(obj);
            }
            catch (Exception ex)
            {
                ViewBag.msg = ex.Message;
                return View(obj);
            }
        }

        // GET: Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(Usercls obj)
        {
            try
            {
                Usercls? u = db.loginfn(obj);

                if (u != null)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, u.UserId.ToString()),
                        new Claim(ClaimTypes.Name, u.Name ?? ""),
                        new Claim(ClaimTypes.Role, u.UserType ?? "")
                    };

                    var identity = new ClaimsIdentity(
                        claims,
                        CookieAuthenticationDefaults.AuthenticationScheme
                    );

                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        principal
                    );

                    if (u.UserType == "Admin")
                    {
                        return RedirectToAction("Dashboard", "Admin");
                    }
                    else if (u.UserType == "Owner")
                    {
                        return RedirectToAction("Dashboard", "Owner");
                    }
                    else if (u.UserType == "Customer")
                    {
                        return RedirectToAction("Dashboard", "Customer");
                    }
                }

                ViewBag.msg = "Invalid Username or Password";
                return View(obj);
            }
            catch (Exception ex)
            {
                ViewBag.msg = ex.Message;
                return View(obj);
            }
        }

        // Logout
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Login");
        }

        // Access Denied
        public IActionResult AccessDenied()
        {
            return View();
        }
        //public IActionResult CreateAdmin()
        //{
        //    db.createadminfn();
        //    return Content("Admin created successfully");
        //}
    }
}
