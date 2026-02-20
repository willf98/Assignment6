using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment6.Model
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }
      
        public int? CategoryId { get; set; }   // nullable because DB allows NULL

        public Category? Category { get; set; } // navigation

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public int Year { get; set; }

        public string? Director { get; set; }  // DB allows null

        public string? Rating { get; set; }    // DB allows null

        public bool Edited { get; set; }       // INTEGER 0/1 in sqlite maps to bool

        public string? LentTo { get; set; }

        public bool CopiedToPlex { get; set; } // exists in DB

        public string? Notes { get; set; }
    }
}