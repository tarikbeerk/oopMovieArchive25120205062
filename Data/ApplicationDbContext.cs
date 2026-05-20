using Microsoft.EntityFrameworkCore;
using MovieArchive.Models;

namespace MovieArchive.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();
}
