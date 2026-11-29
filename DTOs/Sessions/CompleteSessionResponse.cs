using KryptonApi_EFCore.Models.Enums;

namespace KryptonApi_EFCore.DTOs.Sessions;

public class CompleteSessionResponse
{
    public int Id { get; set; }

    public WorkoutSessionEnum Status { get; set; }

    public DateTime? CompletedAt { get; set; }

    public int DurationSeconds { get; set; }

    public int TotalSets { get; set; }

    public int TotalReps { get; set; }

    public int TotalVolumeKg { get; set; }
}
