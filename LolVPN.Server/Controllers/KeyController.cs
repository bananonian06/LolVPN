using LolVPN.Server.Dtos;
using LolVPN.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace LolVPN.Server.Controllers
{
    [Controller]
    [Route("/api/[controller]")]
    public class KeyController(KeyService keyService) : ControllerBase
    {
        [HttpGet("status/{userId}")]
        public async Task<ActionResult<KeyStatusResult>> GetKeyStatus([FromRoute] long userId, CancellationToken token = default)
        {
            var result = await keyService.GetKeyStatusAsync(userId, token);
            return GetResult(result.StatusCode, result.Message, result.Result);
        }

        [HttpPost("generate/{userId}")]
        public async Task<ActionResult<KeyResult>> GenerateKey([FromRoute] long userId, CancellationToken token = default)
        {
            var result = await keyService.GenerateKeyAsync(userId, token);
            return GetResult(result.StatusCode, result.Message, result.Result);
        }

        [HttpPost]
        public async Task<ActionResult<KeyResult>> CreateKey([FromBody] CreateKeyDto dto, CancellationToken token = default)
        {
            var result = await keyService.CreateKeyAsync(dto.TelegramId, dto.KeyValue, token);
            return GetResult(result.StatusCode, result.Message, result.Result);
        }

        private ActionResult<T> GetResult<T>(int code, string? message = null, T? value = null) where T : class
        {
            return code switch
            {
                StatusCodes.Status200OK => value == null ? Ok() : Ok(value),
                _ => StatusCode(code, new { message }),
            };
        }
    }
}