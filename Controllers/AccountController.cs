using Microsoft.AspNetCore.Mvc;
using APPDEV.Models;

namespace APPDEV.Controllers
{
    public class AccountController : Controller
    {
        // GET: Register page
        public IActionResult Register()
        {
            return View();
        }

        // POST: Register page
        [HttpPost]
        public IActionResult Register(RegisterModel model)
        {
            if (ModelState.IsValid)
            {
                // Save user to database

                // Redirect to FillUpInformation after signup
                return RedirectToAction("FillUpInformation", "Account");
            }

            return View(model);
        }
        // GET: Fill up information page (after registration)
        public IActionResult FillUpInformation()
        {
            return View();
        }

        // POST: Fill up information
        [HttpPost]
        public IActionResult FillUpInformation(PersonalDetailsModel model)
        {
            if (ModelState.IsValid)
            {
                // Save personal details
                // Mark user as "InfoFilled = true" in DB

                // Redirect to Home page (FindWorker)
                return RedirectToAction("FindWorker", "Home");
            }
            return View(model);
        }

        // GET: Login page
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login page
        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (ModelState.IsValid)
            {
                // Validate credentials
                // If valid, redirect to Home/Index
                return RedirectToAction("Index", "Home");
            }
            return View(model);
        }
    }
}
