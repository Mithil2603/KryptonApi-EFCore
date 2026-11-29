using System.Net;
using KryptonApi_EFCore.Common.Exceptions;
using KryptonApi_EFCore.Data;
using KryptonApi_EFCore.DTOs.Sessions;
using KryptonApi_EFCore.Models;
using KryptonApi_EFCore.Models.Enums;
using KryptonApi_EFCore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KryptonApi_EFCore.Services;

public class SessionService : ISessionService
{
    private readonly ApplicationDbContext _dbContext;

    public SessionService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<SessionResponse> StartSession(StartSessionRequest request, Guid userId)
    {
        var workoutExists = await _dbContext.Workouts.FirstOrDefaultAsync(w => w.Id == request.WorkoutId);

        if (workoutExists is null)
        {
            throw new AppException("Workout doesn't exists!", HttpStatusCode.NotFound);
        }

        if (workoutExists.OwnerUserId is not null && workoutExists.OwnerUserId != userId)
        {
            throw new AppException("You don't have access to this workout", HttpStatusCode.Forbidden);
        }

        var session = new WorkoutSessionDataModel
        {
            UserId = userId,
            WorkoutId = workoutExists.Id,
            Status = WorkoutSessionEnum.InProgress,
            StartedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.WorkoutSessions.Add(session);
        await _dbContext.SaveChangesAsync();

        return new SessionResponse
        {
            Id = session.Id,
            WorkoutId = session.WorkoutId,
            StartedAt = session.StartedAt,
            Status = session.Status
        };
    }

    public async Task<SessionLogResponse> LogSet(SessionLogRequest request, int sessionId, Guid userId)
    {
        var sessionExists = await _dbContext.WorkoutSessions.FirstOrDefaultAsync(ws => ws.Id == sessionId);

        if (sessionExists is null)
        {
            throw new AppException("Session doesn't exists!", HttpStatusCode.NotFound);
        }

        if (sessionExists.UserId != userId)
        {
            throw new AppException("You don't have access to this session", HttpStatusCode.Forbidden);
        }

        if (sessionExists.Status != WorkoutSessionEnum.InProgress)
        {
            throw new AppException("Session has already ended.", HttpStatusCode.BadRequest);
        }

        var setLog = new SetLogDataModel
        {
            SessionId = sessionId,
            ExerciseId = request.ExerciseId,
            SetNumber = request.SetNumber,
            Reps = request.Reps,
            WeightKg = request.WeightKg,
            DurationSeconds = request.DurationSeconds,
            LoggedAt = DateTime.UtcNow
        };

        _dbContext.SetLogs.Add(setLog);
        await _dbContext.SaveChangesAsync();

        return new SessionLogResponse
        {
            Id = setLog.Id,
            ExerciseId = setLog.ExerciseId,
            SetNumber = setLog.SetNumber,
            Reps = setLog.Reps,
            WeightKg = setLog.WeightKg,
            DurationSeconds = setLog.DurationSeconds
        };
    }

    public async Task<CompleteSessionResponse> CompleteSession(int sessionId, Guid userId)
    {
        var sessionExists = await _dbContext.WorkoutSessions.FirstOrDefaultAsync(ws => ws.Id == sessionId);

        if (sessionExists is null)
        {
            throw new AppException("Session doesn't exists!", HttpStatusCode.NotFound);
        }

        if (sessionExists.UserId != userId)
        {
            throw new AppException("You don't have access to this session", HttpStatusCode.Forbidden);
        }

        if (sessionExists.Status != WorkoutSessionEnum.InProgress)
        {
            throw new AppException("Session has already ended.", HttpStatusCode.BadRequest);
        }

        var setLogs = await _dbContext.SetLogs.Where(s => s.SessionId == sessionId).ToListAsync();

        var totalSets = setLogs.Count;
        var totalReps = setLogs.Sum(s => s.Reps ?? 0);
        var totalVolumeKg = setLogs.Sum(s => (int)((s.Reps ?? 0) * (s.WeightKg ?? 0)));

        sessionExists.CompletedAt = DateTime.UtcNow;
        sessionExists.Status = WorkoutSessionEnum.Completed;
        sessionExists.DurationSeconds = (int)(sessionExists.CompletedAt.Value - sessionExists.StartedAt).TotalSeconds;
        sessionExists.TotalSets = totalSets;
        sessionExists.TotalReps = totalReps;
        sessionExists.TotalVolumeKg = totalVolumeKg;

        await _dbContext.SaveChangesAsync();

        return new CompleteSessionResponse
        {
            Id = sessionExists.Id,
            Status = sessionExists.Status,
            CompletedAt = sessionExists.CompletedAt,
            DurationSeconds = sessionExists.DurationSeconds,
            TotalSets = sessionExists.TotalSets,
            TotalReps = sessionExists.TotalReps,
            TotalVolumeKg = sessionExists.TotalVolumeKg
        };
    }
}