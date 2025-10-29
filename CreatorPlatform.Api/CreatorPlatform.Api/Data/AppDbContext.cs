using CreatorPlatform.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CreatorPlatform.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> opt) : DbContext(opt)
{
    public DbSet<Content> Contents => Set<Content>();
    public DbSet<Playlist> Playlists => Set<Playlist>();
    public DbSet<PlaylistItem> PlaylistItems => Set<PlaylistItem>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<PlaylistItem>().HasKey(pi => new { pi.PlaylistId, pi.ContentId });

        mb.Entity<PlaylistItem>()
          .HasOne(pi => pi.Playlist)
          .WithMany(p => p.Items)
          .HasForeignKey(pi => pi.PlaylistId)
          .OnDelete(DeleteBehavior.Cascade);

        mb.Entity<PlaylistItem>()
          .HasOne(pi => pi.Content)
          .WithMany(c => c.PlaylistItems)
          .HasForeignKey(pi => pi.ContentId)
          .OnDelete(DeleteBehavior.Cascade);
    }
}