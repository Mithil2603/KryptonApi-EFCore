using KryptonApi_EFCore.DTOs.Sessions;
using Microsoft.AspNetCore.Mvc;

namespace KryptonApi_EFCore.Services.Interfaces;

public interface ISessionService
{
    Task<SessionResponse> StartSession(StartSessionRequest request, Guid userId);

    Task<SessionLogResponse> LogSet(SessionLogRequest request, int sessionId, Guid userId);

    Task<CompleteSessionResponse> CompleteSession(int sessionId, Guid userId);

    Task<CompleteSessionResponse> AbandonSession(int sessionId, Guid userId);

    Task<SessionDetailResponse> GetSessionById(int sessionId, Guid userId);

    Task<SwapExerciseResponse> SwapExercise(SwapExerciseRequest request, int sessionId, Guid userId);
}