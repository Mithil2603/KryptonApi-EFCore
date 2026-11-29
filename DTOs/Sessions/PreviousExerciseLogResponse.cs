namespace KryptonApi_EFCore.DTOs.Sessions;

public class PreviousExerciseLogResponse
{
    public int ExerciseId { get; set; }

    public int SessionId { get; set; }

    public DateTime CompletedAt { get; set; }

    public List<SessionLogResponse> Sets { get; set; } = [];
}
