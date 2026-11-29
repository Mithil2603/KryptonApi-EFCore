using KryptonApi_EFCore.DTOs.Workouts;

namespace KryptonApi_EFCore.Services.Interfaces;

public interface IWorkoutService
{
    Task<List<WorkoutSummaryResponse>> GetWorkouts(Guid userId);

    Task<WorkoutDetailResponse> GetWorkoutById(int workoutId, Guid userId);
}
