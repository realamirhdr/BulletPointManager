using BulletPointManager.Models;
using BulletPointManager.Services;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace BulletPointManager.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BulletPointController : ControllerBase
{
    private readonly IBulletPointService _bulletPointService;

    public BulletPointController(IBulletPointService bulletPointService)
    {
        _bulletPointService = bulletPointService;
    }

    [HttpGet]
    [Route("Search")]
    public async Task<IActionResult> Search(
        [FromQuery] string? q,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var results = await _bulletPointService.SearchRankedAsync(q, page, pageSize);
        return Ok(results);
    }

    [HttpGet]
    [Route("All")]

    public async Task<IActionResult> GetAll()
    {
        var results = await _bulletPointService.GetAll();
        return Ok(results);
    }

    [HttpPost]
    [Route("Create")]

    public async Task<IActionResult> Create(
        [FromBody] BulletPointVM bp)
    {
        if (string.IsNullOrWhiteSpace(bp.Statement))
        {
            return BadRequest("Statement is required");
        }

        await _bulletPointService.Create(bp.Adapt<BulletPoint>());

        return Ok();
    }


    [HttpDelete]
    [Route("Delete")]

    public async Task<IActionResult> Delete(
        [FromBody] int bpId)
    {
        await _bulletPointService.Delete(bpId);

        return Ok();
    }

    [HttpPut]
    [Route("Update")]

    public async Task<IActionResult> Update(
        [FromBody] BulletPointVM bp)
    {
        await _bulletPointService.Update(bp.Adapt<BulletPoint>());

        return Ok();
    }
}