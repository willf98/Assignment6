using Microsoft.EntityFrameworkCore;
using Assignment6.Models;

namespace Assignment6.Data
{
    public class MovieCollectionContext : DbContext
    {
        public MovieCollectionContext(DbContextOptions<MovieCollectionContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; } = null!;

    }
}
