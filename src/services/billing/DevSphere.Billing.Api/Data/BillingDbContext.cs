using DevSphere.Shared.Contracts.Models;
using DevSphere.Shared.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DevSphere.Billing.Api.Data;

public class BillingDbContext : BaseDbContext
{
    public BillingDbContext(DbContextOptions<BillingDbContext> options) : base(options) { }

    public DbSet<UsageRecord> UsageRecords => Set<UsageRecord>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("billing");

        builder.Entity<UsageRecord>(entity =>
        {
            entity.ToTable("UsageRecords");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.OrganizationId, e.PeriodStart });
        });

        builder.Entity<Subscription>(entity =>
        {
            entity.ToTable("Subscriptions");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.StripeSubscriptionId).HasMaxLength(256);
            entity.Property(e => e.PlanName).HasMaxLength(64);
            entity.HasIndex(e => e.OrganizationId).IsUnique();
        });
    }
}

public class Subscription
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrganizationId { get; set; }
    public string PlanName { get; set; } = "free";
    public string Status { get; set; } = "active";
    public string? StripeSubscriptionId { get; set; }
    public DateTime? CurrentPeriodEnd { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
