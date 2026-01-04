using System.ComponentModel.DataAnnotations;

namespace Dailyupdate.Models
{
    public class Tag
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Color { get; set; } = "#3498db"; // Default blue color

        // Navigation property for many-to-many relationship with JournalEntries
        public List<JournalEntry> JournalEntries { get; set; } = new List<JournalEntry>();
    }
}
