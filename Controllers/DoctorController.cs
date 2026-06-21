using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediCareMVC.Data;

namespace MediCareMVC.Controllers
{
    [Authorize]
    public class DoctorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DoctorController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Doctor?specialty=Internal Medicine
        public async Task<IActionResult> Index(string? specialty)
        {
            ViewData["Title"] = string.IsNullOrEmpty(specialty) ? "Doctors" : $"{specialty} Doctors";
            ViewData["Specialty"] = specialty ?? "All";

            var doctors = string.IsNullOrEmpty(specialty)
                ? await _context.Doctors.ToListAsync()
                : await _context.Doctors.Where(d => d.Specialty == specialty).ToListAsync();

            return View(doctors);
        }
    }
}
