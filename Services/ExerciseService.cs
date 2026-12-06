using System.Net;
using KryptonApi_EFCore.Common.Exceptions;
using KryptonApi_EFCore.Data;
using KryptonApi_EFCore.DTOs.Exercises;
using KryptonApi_EFCore.Models;
using KryptonApi_EFCore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KryptonApi_EFCore.Services;

public class ExerciseService : IExerciseService
{
    private readonly ApplicationDbContext _dbContext;

    public ExerciseService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<ExerciseSummaryResponse>> GetExercises()
    {
        var exercises = await _dbContext.Exercises
            .Where(e => e.IsActive)
            .OrderBy(e => e.Name)
            .ToListAsync();

        var exerciseIds = exercises.Select(e => e.Id).ToList();

        var mediaByExerciseId = (await _dbContext.ExerciseMedia
                .Where(m => exerciseIds.Contains(m.ExerciseId))
                .ToListAsync())
            .GroupBy(m => m.ExerciseId)
            .ToDictionary(g => g.Key, g => (IReadOnlyCollection<ExerciseMediaDataModel>)g.ToList());

        return exercises.Select(e =>
        {
            var media = mediaByExerciseId.GetValueOrDefault(e.Id, []);

            return new ExerciseSummaryResponse
            {
                Id = e.Id,
                Name = e.Name,
                Category = e.Category,
                MuscleGroup = e.MuscleGroup,
                Equipment = e.Equipment,
                HasVideo = ExerciseDemoBuilder.HasVideo(media),
                Thumbnail = ExerciseDemoBuilder.BuildThumbnail(media),
            };
        }).ToList();
    }

    public async Task<ExerciseDetailResponse> GetExerciseById(int exerciseId)
    {
        var exercise = await _dbContext.Exercises.FirstOrDefaultAsync(e => e.Id == exerciseId && e.IsActive);

        if (exercise is null)
        {
            throw new AppException("Exercise doesn't exist!", HttpStatusCode.NotFound);
        }

        var media = await _dbContext.ExerciseMedia
            .Where(m => m.ExerciseId == exerciseId)
            .ToListAsync();

        return new ExerciseDetailResponse
        {
            Id = exercise.Id,
            Name = exercise.Name,
            Category = exercise.Category,
            MuscleGroup = exercise.MuscleGroup,
            Equipment = exercise.Equipment,
            TrackingType = exercise.TrackingType,
            Level = exercise.Level,
            Description = exercise.Description,
            Demo = ExerciseDemoBuilder.Build(media),
        };
    }
}
