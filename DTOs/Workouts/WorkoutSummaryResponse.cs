namespace KryptonApi_EFCore.DTOs.Workouts;

public class WorkoutSummaryResponse
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? Location { get; set; }

    public int EstimatedMinutes { get; set; }

    public bool IsSystemWorkout { get; set; }
}
