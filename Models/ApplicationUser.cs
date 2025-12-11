using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServerGame106.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Name { get; set; }

        [ForeignKey("Region")]
        public int? RegionId { get; set; }
        public Region? Region { get; set; }

        public string? Avatar { get; set; }
        public bool IsDeleted { get; set; }
        public string? OTP { get; set; }
        public DateTime? OTPExpired { get; set; }
    }
}
