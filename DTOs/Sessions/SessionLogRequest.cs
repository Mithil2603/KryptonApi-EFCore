namespace KryptonApi_EFCore.DTOs.Sessions;

public class SessionLogRequest
{
    public int ExerciseId { get; set; }

    public int SetNumber { get; set; }

    public int? Reps { get; set; }

    public decimal? WeightKg { get; set; }

    public int? DurationSeconds { get; set; }
}