using Microsoft.EntityFrameworkCore;
using MyBank.Application.Interfaces;
using MyBank.Domain.Entities;



namespace MyBank.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<UserTwoFactor> UserTwoFactors { get; set; } = null!;
       public DbSet<TwoFactorCode> TwoFactorCodes { get; set; } = null!;
       public DbSet<TrustedDevice> TrustedDevices { get; set; } = null!;
       public DbSet<TwoFactorAttempt> TwoFactorAttempts { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // User entity configuration using EFCore Fluent API 
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.FirstName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.LastName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.PasswordHash)
                    .IsRequired();

                entity.Property(e => e.Role)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValue("Customer");

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                // Create unique index on email
                entity.HasIndex(e => e.Email)
                    .IsUnique()
                    .HasDatabaseName("IX_Users_Email");
            });

            // UserTwoFactor Configuration
            modelBuilder.Entity<UserTwoFactor>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserId).IsUnique();
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(450);
                entity.Property(e => e.EnabledMethods).HasMaxLength(500);
                entity.Property(e => e.SecretKey).HasMaxLength(100);
                entity.Property(e => e.PhoneNumber).HasMaxLength(50);
                entity.Property(e => e.Email).HasMaxLength(256);

                entity.HasOne(e => e.User)
                    .WithOne(u => u.UserTwoFactor)
                    .HasForeignKey<UserTwoFactor>(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // TwoFactorCode Configuration
            modelBuilder.Entity<TwoFactorCode>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.UserId, e.Code, e.CodeType });
                entity.HasIndex(e => e.ExpiresAt);
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(450);
                entity.Property(e => e.Code).IsRequired().HasMaxLength(20);
                entity.Property(e => e.IpAddress).HasMaxLength(45);

                entity.HasOne(e => e.User)
                    .WithMany(u => u.TwoFactorCodes)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // TrustedDevice Configuration
            modelBuilder.Entity<TrustedDevice>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.UserId, e.DeviceId });
                entity.HasIndex(e => e.ExpiresAt);
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(450);
                entity.Property(e => e.DeviceId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.DeviceName).HasMaxLength(200);
                entity.Property(e => e.UserAgent).HasMaxLength(500);
                entity.Property(e => e.IpAddress).HasMaxLength(45);

                entity.HasOne(e => e.User)
                    .WithMany(u => u.TrustedDevices)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // TwoFactorAttempt Configuration
            modelBuilder.Entity<TwoFactorAttempt>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.UserId, e.AttemptedAt });
                entity.HasIndex(e => new { e.IpAddress, e.AttemptedAt });
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(450);
                entity.Property(e => e.IpAddress).HasMaxLength(45);
                entity.Property(e => e.UserAgent).HasMaxLength(500);
                entity.Property(e => e.FailureReason).HasMaxLength(200);

                entity.HasOne(e => e.User)
                    .WithMany(u => u.TwoFactorAttempts)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });



            base.OnModelCreating(modelBuilder);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Update timestamps for modified entities
            var entries = ChangeTracker.Entries<User>()
                .Where(e => e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
