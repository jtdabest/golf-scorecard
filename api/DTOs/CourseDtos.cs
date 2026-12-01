using System.ComponentModel.DataAnnotations;

namespace GolfScorecard.Api.DTOs;

// What the user sends to CREATE a course
public class CourseCreateDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(150)]
    public string Location { get; set; } = string.Empty;

    [Required]
    public List<HoleCreateDto> Holes { get; set; } = new();
}

public class HoleCreateDto
{
    [Range(1, 18)]
    public int HoleNumber { get; set; }

    [Range(3, 5)]
    public int Par { get; set; }
}

// What the API sends BACK
public class CourseDto
{
    public int CourseId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int TotalPar { get; set; }
    public List<HoleDto> Holes { get; set; } = new();
}

public class HoleDto
{
    public int HoleId { get; set; }
    public int HoleNumber { get; set; }
    public int Par { get; set; }
}