using System.ComponentModel.DataAnnotations;

namespace Assignment6.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public int Year { get; set; }

        [Required]
        public string Director { get; set; } = string.Empty;

        [Required]
        public string Rating { get; set; } = string.Empty;  // G, PG, PG-13, R

        // not required
        public bool Edited { get; set; }

        // not required
        public string? LentTo { get; set; }

        // not required, max 25 chars
        [StringLength(25)]
        public string? Notes { get; set; }
    }
}
