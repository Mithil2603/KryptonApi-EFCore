using KryptonApi_EFCore.DTOs.Exercises;

namespace KryptonApi_EFCore.Services.Interfaces;

public interface IExerciseService
{
    Task<List<ExerciseSummaryResponse>> GetExercises();

    Task<ExerciseDetailResponse> GetExerciseById(int exerciseId);
}
