using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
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

        public EventBusController(MessageBus messageBus)
        {
            _messageBus = messageBus;
        }

        [HttpPost("subscribe-dynamic")]
        public IActionResult SubscribeDynamic([FromBody] DynamicSubscriptionRequest request)
        {
            // Create the function wrapper
            Func<object, Task> dynamicHandler = async (inputData) =>
            {
                // Prepare the globals (pass the event data into the script context)
                var globals = new ScriptGlobals { Data = inputData };

                try
                {
                    // Configure the script engine
                    // We add references to System.Console so the script can log output
                    var options = ScriptOptions.Default
                        .AddReferences(typeof(Console).Assembly)
                        .AddImports("System", "System.Threading.Tasks");

                    // COMPILE AND RUN THE STRING
                    // Note: In production, you might want to compile once and cache the 'runner',
                    // but for this demo, we evaluate on every event trigger.
                    await CSharpScript.EvaluateAsync(request.CodeString, options, globals);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Script Execution Error] {ex.Message}");
                }
            };

            // Register the wrapper to the bus
            _messageBus.Subscribe(request.Topic, dynamicHandler);

            return Ok($"Successfully compiled and subscribed code to topic: '{request.Topic}'");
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
