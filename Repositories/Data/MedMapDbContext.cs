using MedMapTr.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace MedMapTr.Repositories.Data;

public class MedMapDbContext : DbContext
{
    public MedMapDbContext(DbContextOptions<MedMapDbContext> options) : base(options)
    {
    }

    public DbSet<City> Cities => Set<City>();
    public DbSet<District> Districts => Set<District>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<SubDepartment> SubDepartments => Set<SubDepartment>();
    public DbSet<Hospital> Hospitals => Set<Hospital>();
    public DbSet<HospitalSubDepartment> HospitalSubDepartments => Set<HospitalSubDepartment>();
    public DbSet<OccupancyRecord> Occupancies => Set<OccupancyRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HospitalSubDepartment>()
            .HasKey(x => new { x.HospitalId, x.SubDepartmentId });

        modelBuilder.Entity<HospitalSubDepartment>()
            .HasOne<Hospital>()
            .WithMany()
            .HasForeignKey(x => x.HospitalId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<HospitalSubDepartment>()
            .HasOne<SubDepartment>()
            .WithMany()
            .HasForeignKey(x => x.SubDepartmentId)
            .OnDelete(DeleteBehavior.Cascade);

        base.OnModelCreating(modelBuilder);
    }

    public override int SaveChanges()
    {
        ApplyTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyTimestamps()
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }
    }
}
