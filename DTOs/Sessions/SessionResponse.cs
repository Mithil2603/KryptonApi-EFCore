using KryptonApi_EFCore.Models.Enums;

namespace KryptonApi_EFCore.DTOs.Sessions;

public class SessionResponse
{
    public int Id { get; set; }

    public int WorkoutId { get; set; }

    public DateTime StartedAt { get; set; }

    public WorkoutSessionEnum Status { get; set; }
}