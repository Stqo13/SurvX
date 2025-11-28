using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SurvX.Infrastructure.Models;
using SurvX.Infrastructure.Models.Enums;

namespace SurvX.Infrastructure;

public class SurvXDbContext
    : IdentityDbContext<SurvXUser, IdentityRole<Guid>, Guid>
{
    public SurvXDbContext()
    {
        
    }

    public SurvXDbContext(DbContextOptions<SurvXDbContext> options)
        : base(options)
    {
    }

    public DbSet<BudgetPeriod> BudgetPeriods { get; set; } = null!;
    public DbSet<Expense> Expenses { get; set; } = null!;
    public DbSet<Place> Places { get; set; } = null!;
    public DbSet<Promotion> Promotions { get; set; } = null!;
    public DbSet<RouteHistory> RouteHistories { get; set; } = null!;
    public DbSet<UserLocation> UserLocations { get; set; } = null!;
    public DbSet<UserTask> UserTasks { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Place>()
            .Property(p => p.Accessibility)
            .HasConversion<int>();
    }
}
