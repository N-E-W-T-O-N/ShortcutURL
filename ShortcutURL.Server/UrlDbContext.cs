using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace ShortcutURL.Server;

public class UrlDbContext(DbContextOptions<UrlDbContext> options)
    : DbContext(options)
{
    DbSet<UrlInfo> Urls {  get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<UserDetails>(entity =>
        {
            entity.ToTable("Users");

            entity.HasKey(e => e.UserId);

            entity.Property(e => e.UserEmail)
                  .IsRequired()
                  .HasMaxLength(256);

            entity.HasIndex(e => e.UserId)
                  .IsUnique();

        });

        // Order configuration
        modelBuilder.Entity<UrlInfo>(entity =>
        {
            entity.ToTable("UrlDetails");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.CreatedOn)
                  .IsRequired();

            entity.HasOne(e => e.User)                 // navigation
                  .WithMany(u => u.Urls)               // collection navigation
                  .HasForeignKey(e => e.UserId)        // FK property
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}