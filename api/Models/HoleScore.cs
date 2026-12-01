namespace GolfScorecard.Api.Models;

public class HoleScore
{
    public int HoleScoreId { get; set; }
    public int RoundId { get; set; }
    public int HoleId { get; set; }
    public int Strokes { get; set; }
    public int? Putts { get; set; }

    public Round Round { get; set; } = null!;
    public Hole Hole { get; set; } = null!;
}