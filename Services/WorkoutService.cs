using System.Net;
using KryptonApi_EFCore.Common.Exceptions;
using KryptonApi_EFCore.Data;
using KryptonApi_EFCore.DTOs.Workouts;
using KryptonApi_EFCore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KryptonApi_EFCore.Services;

public class WorkoutService : IWorkoutService
{
    private readonly ApplicationDbContext _dbContext;

    public WorkoutService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<WorkoutSummaryResponse>> GetWorkouts(Guid userId)
    {
        var workouts = await _dbContext.Workouts
            .Where(w => w.OwnerUserId == null || w.OwnerUserId == userId)
            .OrderBy(w => w.Name)
            .ToListAsync();

        return workouts.Select(w => new WorkoutSummaryResponse
        {
            Id = w.Id,
            Name = w.Name,
            Location = w.Location,
            EstimatedMinutes = w.EstimatedMinutes,
            IsSystemWorkout = w.OwnerUserId == null
        }).ToList();
    }

    public async Task<WorkoutDetailResponse> GetWorkoutById(int workoutId, Guid userId)
    {
        var workout = await _dbContext.Workouts.FirstOrDefaultAsync(w => w.Id == workoutId);

        if (workout is null || (workout.OwnerUserId is not null && workout.OwnerUserId != userId))
        {
            throw new AppException("Workout doesn't exists!", HttpStatusCode.NotFound);
        }

        var workoutExercises = await _dbContext.WorkoutExercises
            .Where(we => we.WorkoutId == workoutId)
            .OrderBy(we => we.OrderIndex)
            .ToListAsync();

        var exerciseIds = workoutExercises.Select(we => we.ExerciseId).ToList();

        var exercises = await _dbContext.Exercises
            .Where(e => exerciseIds.Contains(e.Id))
            .ToDictionaryAsync(e => e.Id);

        return new WorkoutDetailResponse
        {
            Id = workout.Id,
            Name = workout.Name,
            Location = workout.Location,
            EstimatedMinutes = workout.EstimatedMinutes,
            IsSystemWorkout = workout.OwnerUserId == null,
            Exercises = workoutExercises.Select(we => new WorkoutExerciseResponse
            {
                Id = we.Id,
                ExerciseId = we.ExerciseId,
                ExerciseName = exercises[we.ExerciseId].Name,
                OrderIndex = we.OrderIndex,
                Sets = we.Sets,
                Reps = we.Reps,
                DurationSeconds = we.DurationSeconds,
                RestSeconds = we.RestSeconds
            }).ToList()
        };
    }
}
