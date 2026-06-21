using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediCareMVC.Data;
using MediCareMVC.Models;

namespace MediCareMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: /Admin
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Admin Dashboard";
            ViewBag.DoctorCount = await _context.Doctors.CountAsync();
            ViewBag.BookingCount = await _context.Bookings.CountAsync();
            ViewBag.UserCount = _userManager.Users.Count();
            ViewBag.RecentBookings = await _context.Bookings
                .Include(b => b.Doctor)
                .Include(b => b.Patient)
                .OrderByDescending(b => b.BookedAt)
                .Take(5)
                .ToListAsync();

            return View();
        }

        // GET: /Admin/Doctors
        public async Task<IActionResult> Doctors()
        {
            ViewData["Title"] = "Manage Doctors";
            var doctors = await _context.Doctors.OrderBy(d => d.Specialty).ThenBy(d => d.Name).ToListAsync();
            return View(doctors);
        }

        // POST: /Admin/CreateDoctor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDoctor(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                _context.Doctors.Add(doctor);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Dr. {doctor.Name} added successfully!";
            }
            return RedirectToAction("Doctors");
        }

        // POST: /Admin/EditDoctor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDoctor(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                _context.Doctors.Update(doctor);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Dr. {doctor.Name} updated successfully!";
            }
            return RedirectToAction("Doctors");
        }

        // POST: /Admin/DeleteDoctor/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Dr. {doctor.Name} removed.";
            }
            return RedirectToAction("Doctors");
        }

        // GET: /Admin/Bookings
        public async Task<IActionResult> Bookings()
        {
            ViewData["Title"] = "Manage Bookings";
            var bookings = await _context.Bookings
                .Include(b => b.Doctor)
                .Include(b => b.Patient)
                .OrderByDescending(b => b.BookedAt)
                .ToListAsync();
            return View(bookings);
        }

        // POST: /Admin/DeleteBooking/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Booking removed.";
            }
            return RedirectToAction("Bookings");
        }

        // POST: /Admin/ClearAllBookings
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearAllBookings()
        {
            _context.Bookings.RemoveRange(_context.Bookings);
            await _context.SaveChangesAsync();
            TempData["Success"] = "All bookings cleared.";
            return Redirect(Request.Headers["Referer"].ToString() ?? "/Admin");
        }

        // POST: /Admin/ClearUsers
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearUsers()
        {
            var currentUserId = _userManager.GetUserId(User);
            var users = await _userManager.Users.Where(u => u.Id != currentUserId).ToListAsync();
            foreach (var user in users)
            {
                await _userManager.DeleteAsync(user);
            }
            TempData["Success"] = "All patient users cleared.";
            return RedirectToAction("Settings");
        }

        // POST: /Admin/ClearDoctors
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearDoctors()
        {
            _context.Doctors.RemoveRange(_context.Doctors);
            await _context.SaveChangesAsync();
            TempData["Success"] = "All doctors cleared.";
            return RedirectToAction("Settings");
        }

        // GET: /Admin/Settings
        public IActionResult Settings()
        {
            ViewData["Title"] = "System Settings";
            return View();
        }

    }
}
