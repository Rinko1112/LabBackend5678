using System.ComponentModel.DataAnnotations;

namespace ServerGame106.DTO
{
    public class RegisterDTO
    {
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int RegionId { get; set; }
        public string? LinkAvatar { get; set; }
    }
}
