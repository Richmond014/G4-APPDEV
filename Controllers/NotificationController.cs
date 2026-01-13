using Microsoft.AspNetCore.Mvc;
using APPDEV.Models;

namespace APPDEV.Controllers
{
    public class NotificationsController : Controller
    {
        private static List<Notification> _notifications = new List<Notification>
        {
            new Notification { Id = 1, Title = "New Message", Content = "You received a new message from Kyle Bernido.", Timestamp = DateTime.Now.AddMinutes(-5), Type="message" },
            new Notification { Id = 2, Title = "Worker Available", Content = "Roberto Cruz is now available near your location.", Timestamp = DateTime.Now.AddMinutes(-30), Type="info" },
            new Notification { Id = 3, Title = "System Alert", Content = "Your profile needs verification.", Timestamp = DateTime.Now.AddHours(-2), Type="alert" }
        };

        public IActionResult Index()
        {
            // Return notifications sorted newest first
            return View(_notifications.OrderByDescending(n => n.Timestamp).ToList());
        }

        [HttpPost]
        public IActionResult MarkAsRead(int id)
        {
            var notification = _notifications.FirstOrDefault(n => n.Id == id);
            if (notification != null)
            {
                notification.IsRead = true;
            }
            return RedirectToAction("Index");
        }
    }
}
