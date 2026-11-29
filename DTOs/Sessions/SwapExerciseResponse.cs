namespace KryptonApi_EFCore.DTOs.Sessions;

public class SwapExerciseResponse
{
    public int Id { get; set; }

    public int SessionId { get; set; }

    public int OriginalExerciseId { get; set; }

    public int NewExerciseId { get; set; }

    public DateTime SwappedAt { get; set; }
}
