using Devices.Domain;
using Microsoft.EntityFrameworkCore;

namespace Devices.Infrastructure.Persistence;

public class DeviceDbContext : DbContext
{
    public DeviceDbContext(DbContextOptions<DeviceDbContext> options) : base(options)
    {
    }

    public DbSet<Device> Devices => Set<Device>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedAt);
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.IsDeleted).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Brand).HasMaxLength(100).IsRequired();
            entity.Property(e => e.State).HasConversion<string>().HasMaxLength(20);

            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasData(
                new Device
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111101"),
                    Name = "Laptop Pro",
                    Brand = "Acme",
                    State = DeviceState.Available,
                    CreatedBy = "seed",
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    IsDeleted = false
                },
                new Device
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111102"),
                    Name = "Tablet X",
                    Brand = "Acme",
                    State = DeviceState.InUse,
                    CreatedBy = "seed",
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    IsDeleted = false
                },
                new Device
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111103"),
                    Name = "Monitor 27",
                    Brand = "VendorB",
                    State = DeviceState.Available,
                    CreatedBy = "seed",
                    CreatedAt = new DateTime(2025, 1, 3, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    IsDeleted = false
                },
                new Device
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111104"),
                    Name = "Keyboard Wireless",
                    Brand = "VendorB",
                    State = DeviceState.Inactive,
                    CreatedBy = "seed",
                    CreatedAt = new DateTime(2025, 1, 4, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    IsDeleted = false
                }
            );
        });
    }
}
