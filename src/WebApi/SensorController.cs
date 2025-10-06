using Application;
using Microsoft.AspNetCore.Mvc;

namespace WebApi;

[ApiController, Route("api/[controller]")]
public class SensorController : ControllerBase
{
    private readonly ISensorService _service;

    public SensorController(ISensorService service) => _service = service;

    [HttpGet("stats")]
    public Task<StatsDto> GetStats() => _service.GetStatsAsync();

    [HttpGet("recent/{count:int}")]
    public Task<IEnumerable<SensorDto>> GetRecent(int count = 100) => _service.GetRecentAsync(count);
}