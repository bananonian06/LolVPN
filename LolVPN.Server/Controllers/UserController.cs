using LolVPN.Server.Dtos;
using LolVPN.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace LolVPN.Server.Controllers
{
    [Controller]
    [Route("/api/[controller]")]
    public class UserController(UserService userService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<RegisterResult>> Register([FromBody] RegisterDto dto, CancellationToken token = default)
        {
            var result = await userService.RegisterUserAsync(dto.TelegramId, dto.Username, dto.ReferralCode, token);
            return result.StatusCode == StatusCodes.Status200OK || result.StatusCode == StatusCodes.Status201Created
                ? Ok(result.Result)
                : StatusCode(result.StatusCode, new { result.Message });
        }

        [HttpGet("referral/{userId}")]
        public async Task<ActionResult<string>> GetReferralCodeAsync([FromRoute] long userId, CancellationToken token = default)
        {
            var code = await userService.GetReferralCodeAsync(userId, token);
            Console.WriteLine($"ReferralCode for {userId}: '{code}'");
            return code != null ? Ok(code) : NotFound();
        }

        [HttpGet("all")]
        public async Task<ActionResult<List<long>>> GetAllUsers(CancellationToken token = default)
        {
            var ids = await userService.GerAllTelegramIdAsync(token);
            return Ok(ids);
        }
        [HttpPost("ban/{userId}")]
        public async Task<ActionResult> BanUser([FromRoute] long userId, CancellationToken token = default)
        {
            var isBanned =await userService.BanUserAsync(userId,token);

            return Ok(new {isBanned});
        }
    }
}
