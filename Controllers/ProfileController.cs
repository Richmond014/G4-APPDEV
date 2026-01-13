using Microsoft.AspNetCore.Mvc;
using APPDEV.Models;

namespace APPDEV.Controllers
{
    public class ProfileController : Controller
    {
        // Dummy data for now; later you can fetch from database
        private static ProfileModel _userProfile = new ProfileModel
        {
            FirstName = "Michael",
            LastName = "Racelis",
            Email = "michael@example.com",
            PhoneNumber = "09123456789",
            Address = "123 Main Street, City",
            ProfileImageUrl = "/images/default-profile.png"
        };

        public IActionResult Index()
        {
            return View(_userProfile);
        }

        [HttpPost]
        public IActionResult UpdateProfile(ProfileModel model)
        {
            if (ModelState.IsValid)
            {
                // Save changes (for now we just update the static model)
                _userProfile.FirstName = model.FirstName;
                _userProfile.LastName = model.LastName;
                _userProfile.Email = model.Email;
                _userProfile.PhoneNumber = model.PhoneNumber;
                _userProfile.Address = model.Address;
                if (!string.IsNullOrEmpty(model.ProfileImageUrl))
                {
                    _userProfile.ProfileImageUrl = model.ProfileImageUrl;
                }

                TempData["Success"] = "Profile updated successfully!";
                return RedirectToAction("Index");
            }
            return View("Index", model);
        }
    }
}
