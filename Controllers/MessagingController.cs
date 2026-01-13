using Microsoft.AspNetCore.Mvc;
using APPDEV.Models;

namespace APPDEV.Controllers
{
    public class MessagingController : Controller
    {
        private static List<Message> _messages = new List<Message>
        {
            new Message { Id = 1, Sender = "Kyle Bernido", Receiver = "You", Content = "Hi! Can you help with carpentry?", Timestamp = DateTime.Now.AddMinutes(-10) },
            new Message { Id = 2, Sender = "Vivian Yambao", Receiver = "You", Content = "Are you available tomorrow?", Timestamp = DateTime.Now.AddMinutes(-5) }
        };

        // GET: Messaging
        public IActionResult Index(string receiver)
        {
            ViewBag.Receiver = receiver; // pre-fill recipient
            return View(_messages.OrderByDescending(m => m.Timestamp).ToList());
        }

        // POST: Messaging/Send
        [HttpPost]
        public IActionResult Send(string receiver, string content)
        {
            if (!string.IsNullOrWhiteSpace(content))
            {
                _messages.Add(new Message
                {
                    Id = _messages.Any() ? _messages.Max(m => m.Id) + 1 : 1,
                    Sender = "You",
                    Receiver = receiver,
                    Content = content,
                    Timestamp = DateTime.Now
                });
            }
            return RedirectToAction("Index", new { receiver });
        }
    }
}