using KryptonApi_EFCore.Models.Enums;
using Microsoft.AspNetCore.Http;

namespace KryptonApi_EFCore.DTOs.Admin;

public class UploadExerciseMediaRequest
{
    public required IFormFile File { get; set; }

    public required string SourceName { get; set; }

    public string? SourceUrl { get; set; }

    public required string License { get; set; }

    public string? Creator { get; set; }

    public MediaAngleEnum Angle { get; set; } = MediaAngleEnum.Front;

    public bool IsPrimary { get; set; }
}
