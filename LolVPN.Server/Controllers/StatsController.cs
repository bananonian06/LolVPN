using LolVPN.Server.Dtos;
using LolVPN.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace LolVPN.Server.Controllers
{
    [Controller]
    [Route("/api/[controller]")]
    public class StatsController(StatsService statsService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<StatsResult>> GetStats(CancellationToken token = default)
        {
            var result = await statsService.GetStatsAsync(token);
            return Ok(result);
        }
    }
}
