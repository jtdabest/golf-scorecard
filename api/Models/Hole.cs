namespace GolfScorecard.Api.Models;

public class Hole
{
    public int HoleId { get; set; }
    public int CourseId { get; set; }
    public int HoleNumber { get; set; }
    public int Par { get; set; }

    public Course Course { get; set; } = null!;
    public List<HoleScore> HoleScores { get; set; } = new();
}