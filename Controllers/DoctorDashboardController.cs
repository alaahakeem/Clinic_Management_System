using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediCareMVC.Data;
using MediCareMVC.Models;

namespace MediCareMVC.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class DoctorDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DoctorDashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /DoctorDashboard
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Doctor Schedule";
            var userId = _userManager.GetUserId(User);

            var doctor = await _context.Doctors
                .Include(d => d.Bookings)
                .ThenInclude(b => b.Patient)
                .FirstOrDefaultAsync(d => d.ApplicationUserId == userId);

            if (doctor == null) return NotFound("Doctor profile not found.");

            return View(doctor);
        }

        // POST: /DoctorDashboard/UpdateBookingStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBookingStatus(int bookingId, string status)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking != null)
            {
                if (Enum.TryParse<BookingStatus>(status, out var newStatus))
                {
                    booking.Status = newStatus;
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Booking status updated to " + status;
                }
            }
            return RedirectToAction("Index");
        }
    }
}
