using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SurvX.Infrastructure.Models;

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

    public virtual DbSet<BudgetPeriod> BudgetPeriods { get; set; } = null!;
    public virtual DbSet<Expense> Expenses { get; set; } = null!;
    public virtual DbSet<Place> Places { get; set; } = null!;
    public virtual DbSet<Promotion> Promotions { get; set; } = null!;
    public virtual DbSet<RouteHistory> RouteHistories { get; set; } = null!;
    public virtual DbSet<UserLocation> UserLocations { get; set; } = null!;
    public virtual DbSet<UserTask> UserTasks { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Place>()
            .Property(p => p.Accessibility)
            .HasConversion<int>();
    }
}
