using Microsoft.AspNetCore.Identity;

namespace MediCareMVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
