using Microsoft.EntityFrameworkCore;
using SurvX.Infrastructure.Models;

namespace SurvX.Infrastructure;

public class SurvXDbContext : DbContext
{
    public SurvXDbContext()
    {
    }

    public SurvXDbContext(DbContextOptions options)
        :base(options)
    {
    }

    public DbSet<BudgetPeriod> BudgetPeriods { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<Place> Places { get; set; }
    public DbSet<Promotion> Promotions { get; set; }
    public DbSet<RouteHistory> RouteHistories { get; set; }
    public DbSet<UserLocation> UserLocations { get; set; }
    public DbSet<UserTask> UserTask { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }
}
