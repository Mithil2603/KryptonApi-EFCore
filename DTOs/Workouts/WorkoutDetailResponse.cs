namespace KryptonApi_EFCore.DTOs.Workouts;

public class WorkoutDetailResponse
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? Location { get; set; }

    public int EstimatedMinutes { get; set; }

    public bool IsSystemWorkout { get; set; }

    public List<WorkoutExerciseResponse> Exercises { get; set; } = [];
}
