using LolVPN.Server.Dtos;
using LolVPN.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace LolVPN.Server.Controllers
{
    [Controller]
    [Route("/api/[controller]")]
    public class ProfileController(ProfileService profileService) : ControllerBase
    {
        [HttpGet("{userId}")]
        public async Task<ActionResult<ProfileResult>> GetProfile([FromRoute] long userId, CancellationToken token = default)
        {
            var result = await profileService.GetProfileAsync(userId, token);
            return result.StatusCode == StatusCodes.Status200OK
                ? Ok(result.Result)
                : StatusCode(result.StatusCode, new { result.Message });
        }
    }
}