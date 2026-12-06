using KryptonApi_EFCore.Models.Enums;

namespace KryptonApi_EFCore.DTOs.Exercises;

public class ExerciseDemoVideoResponse
{
    public string Url { get; set; } = string.Empty;

    public string? PosterUrl { get; set; }

    public MediaAngleEnum Angle { get; set; }

    public string Credit { get; set; } = string.Empty;

    public string? CreditUrl { get; set; }
}

public class ExerciseDemoResponse
{
    public string Kind { get; set; } = "images";

    public ExerciseDemoVideoResponse? Video { get; set; }

    public List<string> Images { get; set; } = [];

    public string? Credit { get; set; }

    public string? CreditUrl { get; set; }
}
