using Microsoft.EntityFrameworkCore;
using Server.Models;

namespace Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TaskDto> Tasks => Set<TaskDto>();
    public DbSet<UserEntity> Users => Set<UserEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskDto>().Property(t => t.State).HasConversion<string>();
        modelBuilder.Entity<TaskDto>().Property(t => t.Priority).HasConversion<string>();
        modelBuilder.Entity<UserEntity>().HasIndex(u => u.Username).IsUnique();
    }
}

public class UserEntity
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}
