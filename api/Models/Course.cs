namespace GolfScorecard.Api.Models;

public class Course
{
    public int CourseId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;

    public List<Hole> Holes { get; set; } = new();
    public List<Round> Rounds { get; set; } = new();
}