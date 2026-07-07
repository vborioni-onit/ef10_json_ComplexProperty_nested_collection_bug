using Microsoft.EntityFrameworkCore;

namespace EFCoreComplexCollectionBug;

public class BugReproDbContext : DbContext
{
    public DbSet<DeviceConfigurationsTable> DeviceConfigurations { get; set; }

    public BugReproDbContext(DbContextOptions<BugReproDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DeviceConfigurationsTable>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasMaxLength(200);
            entity.ComplexProperty(b => b.Document, bd => bd.ToJson());
        });
    }
}
