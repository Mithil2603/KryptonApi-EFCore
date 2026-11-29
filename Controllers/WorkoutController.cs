using KryptonApi_EFCore.Extension;
using KryptonApi_EFCore.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KryptonApi_EFCore.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkoutController : ControllerBase
{
    private readonly IWorkoutService _service;

    public WorkoutController(IWorkoutService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetWorkouts()
    {
        var userId = User.GetUserId();
        var response = await _service.GetWorkouts(userId);
        return Ok(response);
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetWorkoutById(int id)
    {
        var userId = User.GetUserId();
        var response = await _service.GetWorkoutById(id, userId);
        return Ok(response);
    }
}
