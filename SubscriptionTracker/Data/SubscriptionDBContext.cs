using Microsoft.EntityFrameworkCore;
using SubscriptionTracker.Models;

namespace SubscriptionTracker.Data;

public class SubscriptionDBContext(DbContextOptions<SubscriptionDBContext> options) : DbContext(options: options)
{
   public DbSet<Subscription> Subscriptions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Subscription>()
            .Property(e => e.Cycle)
            .HasConversion<string>();

        modelBuilder.Entity<Subscription>()
            .Property(e => e.ServiceCategory)
            .HasConversion<string>();

        modelBuilder.Entity<Subscription>()
            .HasIndex(e => e.NextBillingDate);

    }
}