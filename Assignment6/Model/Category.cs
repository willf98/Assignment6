using System.ComponentModel.DataAnnotations;

namespace Assignment6.Model
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        public string? CategoryName { get; set; } // DB likely allows null (safe)

        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}