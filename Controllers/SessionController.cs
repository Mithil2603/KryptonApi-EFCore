using FluentValidation;
using KryptonApi_EFCore.DTOs.Sessions;
using KryptonApi_EFCore.Extension;
using KryptonApi_EFCore.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KryptonApi_EFCore.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SessionController : ControllerBase
{
    private readonly ISessionService _service;
    private readonly IValidator<StartSessionRequest> _startSessionValidator;
    private readonly IValidator<SessionLogRequest> _sessionLogValidator;
    private readonly IValidator<SwapExerciseRequest> _swapExerciseValidator;

    public SessionController(
        ISessionService service,
        IValidator<StartSessionRequest> startSessionValidator,
        IValidator<SessionLogRequest> sessionLogValidator,
        IValidator<SwapExerciseRequest> swapExerciseValidator)
    {
        _service = service;
        _startSessionValidator = startSessionValidator;
        _sessionLogValidator = sessionLogValidator;
        _swapExerciseValidator = swapExerciseValidator;
    }

    [HttpPost("start")]
    [Authorize]
    public async Task<IActionResult> StartSession(StartSessionRequest request)
    {
        var validationResult = await _startSessionValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var userId = User.GetUserId();
        var response = await _service.StartSession(request, userId);
        return Ok(response);
    }

    [HttpPost("{sessionId}/sets")]
    [Authorize]
    public async Task<IActionResult> LogSet(SessionLogRequest request, int sessionId)
    {
        var validationResult = await _sessionLogValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var userId = User.GetUserId();
        var response = await _service.LogSet(request, sessionId, userId);
        return Ok(response);
    }

    [HttpPost("{sessionId}/complete")]
    [Authorize]
    public async Task<IActionResult> CompleteSession(int sessionId)
    {
        var userId = User.GetUserId();
        var response = await _service.CompleteSession(sessionId, userId);
        return Ok(response);
    }

    [HttpPost("{sessionId}/abandon")]
    [Authorize]
    public async Task<IActionResult> AbandonSession(int sessionId)
    {
        var userId = User.GetUserId();
        var response = await _service.AbandonSession(sessionId, userId);
        return Ok(response);
    }

    [HttpGet("{sessionId}")]
    [Authorize]
    public async Task<IActionResult> GetSessionById(int sessionId)
    {
        var userId = User.GetUserId();
        var response = await _service.GetSessionById(sessionId, userId);
        return Ok(response);
    }

    [HttpPost("{sessionId}/swap")]
    [Authorize]
    public async Task<IActionResult> SwapExercise(SwapExerciseRequest request, int sessionId)
    {
        var validationResult = await _swapExerciseValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var userId = User.GetUserId();
        var response = await _service.SwapExercise(request, sessionId, userId);
        return Ok(response);
    }
}