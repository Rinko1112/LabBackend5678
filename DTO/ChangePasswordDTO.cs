using System.ComponentModel.DataAnnotations;

namespace ServerGame106.DTO
{
    public class ChangePasswordDTO
    {
        [Required]
        public string UserId { get; set; } = string.Empty;
        [Required]
        public string OldPassword { get; set; } = string.Empty;
        [Required]
        public string NewPassword { get; set; } = string.Empty;
    }
}
