using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;
using TestCaseGenerator.Domain.Entities;
using TestCaseGenerator.Domain.Enums;
using TestCaseGenerator.Infrastructure.Auth.Entities;

namespace TestCaseGenerator.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<UserStory> UserStories { get; set; } = null!;
    public DbSet<Domain.Entities.TestCase> TestCases { get; set; } = null!;
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
    public DbSet<AuditLog> AuditLogs { get; set; } = null!;

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserStory>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.UserId).HasMaxLength(450).IsRequired();
            e.Property(x => x.Title).HasMaxLength(500).IsRequired();
            e.Property(x => x.Role).HasMaxLength(200).IsRequired();
            e.Property(x => x.Feature).HasMaxLength(2000).IsRequired();
            e.Property(x => x.Benefit).HasMaxLength(2000).IsRequired();
            e.Property(x => x.GivenCondition).HasMaxLength(1000).IsRequired();
            e.Property(x => x.WhenEvent).HasMaxLength(1000).IsRequired();
            e.Property(x => x.ThenAction).HasMaxLength(1000).IsRequired();
            e.Property(x => x.AcceptanceCriteria).IsRequired();
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(50);
            e.HasMany(x => x.TestCases).WithOne(x => x.UserStory)
                .HasForeignKey(x => x.UserStoryId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => x.UserId);
            e.HasIndex(x => x.Status);
        });

        // Modified by AI on 05/08/2026. Edit #2.
        modelBuilder.Entity<Domain.Entities.TestCase>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.TestCaseId).HasMaxLength(50).IsRequired();
            e.Property(x => x.Title).HasMaxLength(500).IsRequired();
            e.Property(x => x.Type).HasConversion<string>().HasMaxLength(50);
            e.Property(x => x.Priority).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.TestSteps)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>())
                .Metadata.SetValueComparer(new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<List<string>>(
                    (a, b) => a != null && b != null && a.SequenceEqual(b),
                    c => c.Aggregate(0, (h, s) => HashCode.Combine(h, s.GetHashCode())),
                    c => c.ToList()));
            e.HasIndex(x => new { x.UserStoryId, x.Type });
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Token).HasMaxLength(500).IsRequired();
            e.HasIndex(x => x.Token).IsUnique();
            e.HasIndex(x => x.UserId);
            e.HasOne(x => x.User).WithMany()
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AuditLog>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Action).HasMaxLength(100).IsRequired();
            e.Property(x => x.EntityType).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.UserId);
            e.HasIndex(x => x.EntityId);
        });

        // SQLite does not support DateTimeOffset natively — convert to long (Unix ms) for test compatibility
        if (Database.ProviderName == "Microsoft.EntityFrameworkCore.Sqlite")
        {
            // Modified by AI on 05/24/2025. Edit #1.
            var converter = new ValueConverter<DateTimeOffset, long>(
                v => v.ToUnixTimeMilliseconds(),
                v => DateTimeOffset.FromUnixTimeMilliseconds(v));
            var nullableConverter = new ValueConverter<DateTimeOffset?, long?>(
                v => v == null ? null : v.Value.ToUnixTimeMilliseconds(),
                v => v == null ? null : DateTimeOffset.FromUnixTimeMilliseconds(v.Value));

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateTimeOffset))
                        property.SetValueConverter(converter);
                    else if (property.ClrType == typeof(DateTimeOffset?))
                        property.SetValueConverter(nullableConverter);
                }
            }
        }
    }
}
