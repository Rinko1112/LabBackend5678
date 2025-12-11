using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServerGame106.Models
{
    public class LevelResult
    {
        [Key]
        public int QuizResultId { get; set; }

        [ForeignKey("User")]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        [ForeignKey("GameLevel")]
        public int LevelId { get; set; }
        public GameLevel? GameLevel { get; set; }

        public int Score { get; set; }
        public DateTime CompletionDate { get; set; }
    }
}
