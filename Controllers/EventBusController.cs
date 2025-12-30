using Microsoft.AspNetCore.Mvc;
using EventBus.Models;
using EventBus.Service;
using System.Text.Json;

namespace EventBus.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventBusController : ControllerBase
    {

        private readonly MessageBus _messageBus;
        private readonly DynamicSubscriptionService _dynamicSubscriptionService;

        public EventBusController(MessageBus messageBus, DynamicSubscriptionService dynamicSubscriptionService)
        {
            _messageBus = messageBus;
            _dynamicSubscriptionService = dynamicSubscriptionService;
        }

        [HttpPost("subscribe-dynamic")]
        public async Task<IActionResult> SubscribeDynamic([FromBody] DynamicSubscriptionRequest request)
        {
            try
            {
                var result = await _dynamicSubscriptionService.SubscribeDynamicAsync(request);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("publish")]
        public async Task<IActionResult> Publish([FromBody] PublishRequest request)
        {
            // We serialize the payload just for logging visibility
            var json = JsonSerializer.Serialize(request.Payload);
            Console.WriteLine($"\n[API] Publishing to '{request.Topic}': {json}");

            await _messageBus.PublishAsync(request.Topic, request.Payload);

            return Ok("Event published.");
        }

    }
}
