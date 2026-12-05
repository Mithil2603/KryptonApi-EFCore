using KryptonApi_EFCore.Models.Enums;

namespace KryptonApi_EFCore.Models;

public class ExerciseMuscleDataModel
{
    public int Id { get; set; }

    public int ExerciseId { get; set; }

    public MuscleEnum Muscle { get; set; }

    public bool IsPrimary { get; set; }
}
