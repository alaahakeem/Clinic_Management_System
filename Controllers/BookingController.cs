using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediCareMVC.Data;
using MediCareMVC.Models;

namespace MediCareMVC.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Booking
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "My Bookings";

            var userId = _userManager.GetUserId(User);
            var bookings = await _context.Bookings
                .Include(b => b.Doctor)
                .Where(b => b.PatientId == userId)
                .OrderByDescending(b => b.BookedAt)
                .ToListAsync();

            return View(bookings);
        }

        // POST: /Booking/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int doctorId, string day, string time)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var doctor = await _context.Doctors.FindAsync(doctorId);
            if (doctor == null) return NotFound();

            var booking = new Booking
            {
                PatientId = userId,
                DoctorId = doctorId,
                Day = day,
                Time = time,
                Status = BookingStatus.Pending,
                BookedAt = DateTime.UtcNow
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            TempData["BookingSuccess"] = $"Booking confirmed with {doctor.Name} on {day} at {time}!";
            return RedirectToAction("Index");
        }

        // POST: /Booking/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == id && b.PatientId == userId);

            if (booking == null) return NotFound();

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            TempData["BookingSuccess"] = "Booking cancelled successfully.";
            return RedirectToAction("Index");
        }

        // POST: /Booking/DeleteAll
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAll()
        {
            var userId = _userManager.GetUserId(User);
            var bookings = _context.Bookings.Where(b => b.PatientId == userId);

            _context.Bookings.RemoveRange(bookings);
            await _context.SaveChangesAsync();

            TempData["BookingSuccess"] = "All bookings cleared.";
            return RedirectToAction("Index");
        }
    }
}
