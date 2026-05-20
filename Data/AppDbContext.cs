using Microsoft.EntityFrameworkCore;
using webapidotnetcore.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Example table
    public DbSet<Character> Characters { get; set; }
}