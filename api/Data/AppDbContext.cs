using GolfScorecard.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GolfScorecard.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Hole> Holes => Set<Hole>();
    public DbSet<Round> Rounds => Set<Round>();
    public DbSet<HoleScore> HoleScores => Set<HoleScore>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Two users can't share the same email
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // A course can't have two "Hole 5"s
        modelBuilder.Entity<Hole>()
            .HasIndex(h => new { h.CourseId, h.HoleNumber })
            .IsUnique();

        // A hole can't be scored twice in one round
        modelBuilder.Entity<HoleScore>()
            .HasIndex(s => new { s.RoundId, s.HoleId })
            .IsUnique();

        // Par must be 3, 4 or 5
        modelBuilder.Entity<Hole>()
            .ToTable(t => t.HasCheckConstraint("CK_Hole_Par", "\"Par\" BETWEEN 3 AND 5"));

        // Strokes must be at least 1, and putts can't be negative
        modelBuilder.Entity<HoleScore>()
            .ToTable(t =>
            {
                t.HasCheckConstraint("CK_HoleScore_Strokes", "\"Strokes\" >= 1");
                t.HasCheckConstraint("CK_HoleScore_Putts", "\"Putts\" IS NULL OR \"Putts\" >= 0");
            });
    }
}