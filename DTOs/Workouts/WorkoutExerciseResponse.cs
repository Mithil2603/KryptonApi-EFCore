namespace KryptonApi_EFCore.DTOs.Workouts;

public class WorkoutExerciseResponse
{
    public int Id { get; set; }

    public int ExerciseId { get; set; }

    public required string ExerciseName { get; set; }

    public int OrderIndex { get; set; }

    public int Sets { get; set; }

    public int? Reps { get; set; }

    public int? DurationSeconds { get; set; }

    public int RestSeconds { get; set; }
}
