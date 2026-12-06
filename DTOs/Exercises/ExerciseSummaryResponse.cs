using KryptonApi_EFCore.Models.Enums;

namespace KryptonApi_EFCore.DTOs.Exercises;

public class ExerciseSummaryResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public CategoryEnum Category { get; set; }

    public MuscleGroupEnum MuscleGroup { get; set; }

    public EquipmentEnum Equipment { get; set; }

    public bool HasVideo { get; set; }

    public string? Thumbnail { get; set; }
}
