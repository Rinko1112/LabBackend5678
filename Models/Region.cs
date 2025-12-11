using System.ComponentModel.DataAnnotations;

namespace ServerGame106.Models
{
    public class Region
    {
        [Key]
        public int RegionId { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;

        public ICollection<ApplicationUser>? Users { get; set; }
    }
}
