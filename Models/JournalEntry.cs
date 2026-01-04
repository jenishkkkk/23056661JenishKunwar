using System.ComponentModel.DataAnnotations;

namespace Dailyupdate.Models
{
    public class JournalEntry
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty; // Markdown content

        [Required]
        public DateTime CreatedDate { get; set; }

        public DateTime UpdatedDate { get; set; }

        [MaxLength(50)]
        public string? Mood { get; set; } // Happy, Sad, Neutral, Excited, Grateful, Anxious

        // Navigation property for many-to-many relationship with Tags
        public List<Tag> Tags { get; set; } = new List<Tag>();
    }
}
