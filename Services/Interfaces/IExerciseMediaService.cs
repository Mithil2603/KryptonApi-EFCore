using KryptonApi_EFCore.DTOs.Admin;
using KryptonApi_EFCore.DTOs.Common;

namespace KryptonApi_EFCore.Services.Interfaces;

public interface IExerciseMediaService
{
    Task<List<ExerciseMediaResponse>> GetMediaForExerciseAsync(int exerciseId);

    Task<ExerciseMediaResponse> UploadVideoAsync(int exerciseId, UploadExerciseMediaRequest request);

    Task<ExerciseMediaResponse> LinkVideoAsync(int exerciseId, LinkExerciseMediaRequest request);

    Task SetPrimaryAsync(int mediaId);

    Task DeleteAsync(int mediaId);

    Task<PagedResponse<MissingVideoExerciseResponse>> GetMissingVideoExercisesAsync(int page, int pageSize);
}
