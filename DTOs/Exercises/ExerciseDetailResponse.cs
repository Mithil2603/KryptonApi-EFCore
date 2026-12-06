using KryptonApi_EFCore.Models.Enums;

namespace KryptonApi_EFCore.DTOs.Exercises;

public class ExerciseDetailResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public CategoryEnum Category { get; set; }

    public MuscleGroupEnum MuscleGroup { get; set; }

    public EquipmentEnum Equipment { get; set; }

    public TrackingTypeEnum TrackingType { get; set; }

    public ExerciseLevelEnum? Level { get; set; }

    public string? Description { get; set; }

    public ExerciseDemoResponse Demo { get; set; } = new();
}
