using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediCareMVC.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        // GET: /Home/Index
        public IActionResult Index()
        {
            ViewData["Title"] = "Home";
            return View();
        }

        // GET: /Home/Specialties
        public IActionResult Specialties()
        {
            ViewData["Title"] = "Specialties";
            return View();
        }

        // GET: /Home/Contact
        public IActionResult Contact()
        {
            ViewData["Title"] = "Contact";
            return View();
        }

        // POST: /Home/Contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(string name, string email, string message)
        {
            // In a real app, send email or store the contact message
            TempData["ContactSuccess"] = "Your message has been sent successfully!";
            return RedirectToAction("Contact");
        }
    }
}
