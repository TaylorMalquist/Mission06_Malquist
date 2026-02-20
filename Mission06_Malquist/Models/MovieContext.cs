using Microsoft.EntityFrameworkCore;

namespace Mission06_Malquist.Models
{
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options) : base (options) //constructor
        { 
        }

        public DbSet<movie> Movies {  get; set; }

        public DbSet<Category> Categories { get; set; }
    }
}
