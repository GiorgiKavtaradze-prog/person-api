using WebApi.Models;

namespace WebApi.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Person> People => Set<Person>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Person>(entity =>
        {
            entity.Property(person => person.Salary).HasPrecision(18, 2);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Username).IsUnique();
            entity.Property(u => u.Username).HasMaxLength(100).IsRequired();
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Role).HasMaxLength(50).IsRequired();
        });

        SeedUsers(modelBuilder);
    }

    private static void SeedUsers(ModelBuilder modelBuilder)
    {
        const string adminHash = "10000:+VQ0Q6Dzp+7krvUsF3V8gA==:C6JYoTYTNMb7aFxHFQajkdletpg0SxJLzHe3bQIIufI=";
        const string userHash = "10000:bbybXgQqHCH5f1SV/S/11A==:ntHAnZl3Hlnr7XU+MO1StYDXNxiDHUcxy5J9z7i++MQ=";

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Username = "admin",
                PasswordHash = adminHash,
                Role = Roles.Admin
            },
            new User
            {
                Id = 2,
                Username = "user",
                PasswordHash = userHash,
                Role = Roles.User
            });
    }
}