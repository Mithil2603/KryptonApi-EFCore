namespace KryptonApi_EFCore.Models;

public class ExerciseImageDataModel
{
    public int Id { get; set; }

    public int ExerciseId { get; set; }

    public required string RelativePath { get; set; }

    public int SortOrder { get; set; }
}
