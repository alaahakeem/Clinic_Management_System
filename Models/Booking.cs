using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCareMVC.Models
{
    public enum BookingStatus
    {
        Pending,
        Confirmed,
        Cancelled
    }

    public class Booking
    {
        public int Id { get; set; }

        // Foreign key to patient (ApplicationUser)
        [Required]
        public string PatientId { get; set; } = string.Empty;

        [ForeignKey(nameof(PatientId))]
        public ApplicationUser? Patient { get; set; }

        // Foreign key to doctor
        [Required]
        public int DoctorId { get; set; }

        [ForeignKey(nameof(DoctorId))]
        public Doctor? Doctor { get; set; }

        [Required]
        [StringLength(20)]
        public string Day { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Time { get; set; } = string.Empty;

        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public DateTime BookedAt { get; set; } = DateTime.UtcNow;
    }
}
