using Microsoft.EntityFrameworkCore;
using Game.Models;

namespace Game.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Games> Games => Set<Games>();
    public DbSet<Move> Moves => Set<Move>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.HasIndex(u => u.Username).IsUnique();
            e.Property(u => u.Username).HasMaxLength(32).IsRequired();
            e.Property(u => u.Email).HasMaxLength(128).IsRequired();
        });

        mb.Entity<Games>(e =>
        {
            e.Property(g => g.Board).HasMaxLength(9).IsRequired();

            e.HasOne(g => g.PlayerX).WithMany(u => u.GamesAsX)
                .HasForeignKey(g => g.PlayerXId).OnDelete(DeleteBehavior.Restrict);

            e.HasOne(g => g.PlayerO).WithMany(u => u.GamesAsO)
                .HasForeignKey(g => g.PlayerOId).OnDelete(DeleteBehavior.Restrict);

            e.HasOne(g => g.Winner).WithMany()
                .HasForeignKey(g => g.WinnerId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<Move>(e =>
        {
            e.HasOne(m => m.Game).WithMany(g => g.Moves)
                .HasForeignKey(m => m.GameId).OnDelete(DeleteBehavior.Cascade);

            e.HasOne(m => m.Player).WithMany()
                .HasForeignKey(m => m.PlayerId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<RefreshToken>(e =>
        {
            e.HasIndex(t => t.Token).IsUnique();
            e.HasOne(t => t.User).WithMany(u => u.RefreshTokens)
                .HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}