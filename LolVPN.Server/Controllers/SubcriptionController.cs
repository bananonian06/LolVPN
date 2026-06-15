using LolVPN.Server.Services;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;
using LolVPN.Server.Dtos;

namespace LolVPN.Server.Controllers
{
    [Controller]
    [Route("/api/[controller]")]
    public class SubcriptionController(SubscriptionService subscriptionService) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult> BuySubsription([FromBody] BuySubDto dto, CancellationToken token = default)
        {
            await subscriptionService.BuySubscriptionAsync(dto.TelegramId, dto.Days, token);
            return Ok();
        }
        
    }

}

