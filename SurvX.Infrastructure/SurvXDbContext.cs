using Microsoft.EntityFrameworkCore;

namespace SurvX.Infrastructure;

public class SurvXDbContext : DbContext
{
    public SurvXDbContext()
    {
    }

    public SurvXDbContext(DbContextOptions options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }
}
