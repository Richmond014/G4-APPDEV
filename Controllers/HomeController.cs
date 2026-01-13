using Microsoft.AspNetCore.Mvc;
using APPDEV.Models;

namespace APPDEV.Controllers
{
    public class HomeController : Controller
    {
        // Sample in-memory worker list
        private static List<WorkerModel> _workers = new List<WorkerModel>
        {
            new WorkerModel { Id = 1, Name = "Juan dela Cruz", Skill = "Plumber", Latitude = 14.6130, Longitude = 120.9650, IsAvailable = true },
            new WorkerModel { Id = 2, Name = "Maria Santos", Skill = "Electrician", Latitude = 14.6125, Longitude = 120.9640, IsAvailable = true },
            new WorkerModel { Id = 3, Name = "Pedro Reyes", Skill = "Carpenter", Latitude = 14.6110, Longitude = 120.9635, IsAvailable = true },
            new WorkerModel { Id = 4, Name = "Ana Garcia", Skill = "Painter", Latitude = 14.6150, Longitude = 120.9660, IsAvailable = true },
            new WorkerModel { Id = 5, Name = "Roberto Cruz", Skill = "Mason", Latitude = 14.6100, Longitude = 120.9620, IsAvailable = true }
        };

        // Home page after login
        public IActionResult Index()
        {
            var workers = new List<WorkerModel>(); // fetch from DB in real case
            {
                 return RedirectToAction("FindWorker");
            }
 
            return View();
        }

        // Fill Up Information (GET)
        public IActionResult FillUpInformation()
        {
            return View("~/Views/Account/FillUpInformation.cshtml");
        }

        // Fill Up Information (POST)
        [HttpPost]
        public IActionResult FillUpInformation(PersonalDetailsModel model)
        {
            if (ModelState.IsValid)
            {
                return RedirectToAction("FindWorker");
            }
            return View(model);
        }

        // Find Worker page
        public IActionResult FindWorker()
        {
            // Use Valenzuela center coordinates
            double userLat = 14.69204;
            double userLng = 120.96857;
            double searchRadiusKm = 10; // example radius

            // Find workers within radius
            var nearbyWorkers = _workers
                .Where(w => w.IsAvailable &&
                            CalculateDistance(userLat, userLng, w.Latitude, w.Longitude) <= searchRadiusKm)
                .Select(w => new
                {
                    w.Id,
                    w.Name,
                    w.Skill,
                    DistanceKm = CalculateDistance(userLat, userLng, w.Latitude, w.Longitude)
                })
                .OrderBy(w => w.DistanceKm)
                .ToList();

            ViewBag.Workers = nearbyWorkers;

            return View();
        }

        // Simple Haversine distance calculation
        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371; // Earth radius in km
            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private double ToRadians(double degrees)
        {
            return degrees * Math.PI / 180;
        }
    }

    // Simple Worker model for demo purposes
    public class WorkerModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Skill { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool IsAvailable { get; set; }
    }
}
