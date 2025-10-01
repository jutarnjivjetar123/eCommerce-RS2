using eCommerce.Models.Entities;
using Microsoft.EntityFrameworkCore;

public record AppDbContext(DbSet<Product> Products) : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : this(default)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Optional: configure base properties globally
        modelBuilder.Entity<Product>().Property(p => p.CreatedAt).HasConversion<long>();
        modelBuilder.Entity<Product>().Property(p => p.UpdatedAt).HasConversion<long>();
    }

    public override int SaveChanges()
    {
        SetTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void SetTimestamps()
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        foreach (var entry in ChangeTracker.Entries<BaseEntityClass>())
        {
            if (entry.State == EntityState.Added)
                entry.Entity.CreatedAt = now;

            if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = now;
        }
    }
}
