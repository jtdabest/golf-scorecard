namespace GolfScorecard.Api.Models;

public class Round
{
    public int RoundId { get; set; }
    public int UserId { get; set; }
    public int CourseId { get; set; }
    public DateOnly DatePlayed { get; set; }
    public string? Notes { get; set; }

    public User User { get; set; } = null!;
    public Course Course { get; set; } = null!;
    public List<HoleScore> HoleScores { get; set; } = new();
}