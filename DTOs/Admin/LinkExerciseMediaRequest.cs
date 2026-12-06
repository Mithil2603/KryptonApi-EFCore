using KryptonApi_EFCore.Models.Enums;

namespace KryptonApi_EFCore.DTOs.Admin;

public class LinkExerciseMediaRequest
{
    public required string Url { get; set; }

    public string? PosterUrl { get; set; }

    public int? DurationSeconds { get; set; }

    public MediaAngleEnum Angle { get; set; } = MediaAngleEnum.Front;

    public required string SourceName { get; set; }

    public string? SourceUrl { get; set; }

    public required string License { get; set; }

    public string? Creator { get; set; }

    public bool IsPrimary { get; set; }
}
