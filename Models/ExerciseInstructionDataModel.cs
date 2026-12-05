namespace KryptonApi_EFCore.Models;

public class ExerciseInstructionDataModel
{
    public int Id { get; set; }

    public int ExerciseId { get; set; }

    public int StepNumber { get; set; }

    public required string Text { get; set; }
}
