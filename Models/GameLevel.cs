using System.ComponentModel.DataAnnotations;

namespace ServerGame106.Models
{
    public class GameLevel
    {
        [Key]
        public int LevelId { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        public ICollection<Question>? Questions { get; set; }
    }
}
