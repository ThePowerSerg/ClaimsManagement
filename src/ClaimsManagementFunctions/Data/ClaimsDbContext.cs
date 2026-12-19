using Microsoft.EntityFrameworkCore;
using ClaimsManagementFunctions.Models;

namespace ClaimsManagementFunctions.Data;

public class ClaimsDbContext(
    DbContextOptions<ClaimsDbContext> options) : DbContext(options)
{
    public DbSet<Claim> Claims => Set<Claim>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Claim>(entity =>
        {
            entity.ToTable("Claims");

            entity.HasKey(c => c.Id);

            entity.Property(c => c.ClaimantName)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(c => c.Description)
                .HasMaxLength(500);

            entity.Property(c => c.Amount)
                .HasPrecision(18, 2);

            entity.Property(c => c.Status)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(c => c.CreatedDate)
                .HasDefaultValueSql("SYSUTCDATETIME()");
        });
    }
}