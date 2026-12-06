using KryptonApi_EFCore.DTOs.Admin;
using KryptonApi_EFCore.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KryptonApi_EFCore.Controllers.Admin;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminExerciseMediaController : ControllerBase
{
    private readonly IExerciseMediaService _service;

    public AdminExerciseMediaController(IExerciseMediaService service)
    {
        _service = service;
    }

    [HttpGet("exercises/{id}/media")]
    public async Task<IActionResult> GetMedia(int id)
    {
        var response = await _service.GetMediaForExerciseAsync(id);
        return Ok(response);
    }

    [HttpPost("exercises/{id}/media")]
    [RequestSizeLimit(20_000_000)]
    public async Task<IActionResult> UploadMedia(int id, [FromForm] UploadExerciseMediaRequest request)
    {
        var response = await _service.UploadVideoAsync(id, request);
        return Ok(response);
    }

    [HttpPost("exercises/{id}/media/link")]
    public async Task<IActionResult> LinkMedia(int id, [FromBody] LinkExerciseMediaRequest request)
    {
        var response = await _service.LinkVideoAsync(id, request);
        return Ok(response);
    }

    [HttpGet("exercises/missing-video")]
    public async Task<IActionResult> GetMissingVideoExercises([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var response = await _service.GetMissingVideoExercisesAsync(page, pageSize);
        return Ok(response);
    }

    [HttpPut("media/{mediaId}/primary")]
    public async Task<IActionResult> SetPrimary(int mediaId)
    {
        await _service.SetPrimaryAsync(mediaId);
        return NoContent();
    }

    [HttpDelete("media/{mediaId}")]
    public async Task<IActionResult> DeleteMedia(int mediaId)
    {
        await _service.DeleteAsync(mediaId);
        return NoContent();
    }
}
