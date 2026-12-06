using KryptonApi_EFCore.Models.Enums;

namespace KryptonApi_EFCore.DTOs.Admin;

public class ExerciseMediaResponse
{
    public int Id { get; set; }

    public int ExerciseId { get; set; }

    public MediaTypeEnum Type { get; set; }

    public string Url { get; set; } = string.Empty;

    public string? PosterUrl { get; set; }

    public int SortOrder { get; set; }

    public int? DurationSeconds { get; set; }

    public MediaAngleEnum Angle { get; set; }

    public string SourceName { get; set; } = string.Empty;

    public string? SourceUrl { get; set; }

    public string License { get; set; } = string.Empty;

    public string? Creator { get; set; }

    public bool IsPrimary { get; set; }
}
