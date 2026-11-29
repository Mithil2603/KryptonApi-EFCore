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

    public SessionController(
        ISessionService service,
        IValidator<StartSessionRequest> startSessionValidator,
        IValidator<SessionLogRequest> sessionLogValidator)
    {
        _service = service;
        _startSessionValidator = startSessionValidator;
        _sessionLogValidator = sessionLogValidator;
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
}