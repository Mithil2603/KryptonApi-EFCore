using KryptonApi_EFCore.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KryptonApi_EFCore.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExerciseController : ControllerBase
{
    private readonly IExerciseService _service;

    public ExerciseController(IExerciseService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetExercises()
    {
        var response = await _service.GetExercises();
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetExerciseById(int id)
    {
        var response = await _service.GetExerciseById(id);
        return Ok(response);
    }
}
