using System.ComponentModel.DataAnnotations;

namespace MediCareMVC.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Specialty { get; set; } = string.Empty;

        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// Availability schedule, e.g. "Mon 9AM-1PM, Wed 2PM-6PM"
        /// </summary>
        [StringLength(500)]
        public string AvailableTimes { get; set; } = string.Empty;

        // Identity link
        public string? ApplicationUserId { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }

        // Navigation property
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
