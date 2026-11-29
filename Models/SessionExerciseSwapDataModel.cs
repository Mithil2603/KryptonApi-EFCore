namespace KryptonApi_EFCore.Models;

public class SessionExerciseSwapDataModel
{
    public int Id { get; set; }

    public int SessionId { get; set; }

    public int OriginalExerciseId { get; set; }

    public int NewExerciseId { get; set; }

    public DateTime SwappedAt { get; set; }
}
