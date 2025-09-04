using Microsoft.EntityFrameworkCore;
using sqllinkServer;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Users> Users { get; set; }
    public DbSet<Projects> Projects { get; set; }
}