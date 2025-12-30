using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using EventBus.Models;
using EventBus.Data;
using System.Text.Json;
using System.Net.Http;

namespace EventBus.Service
{
    public class DynamicSubscriptionService
    {
        private readonly MessageBus _messageBus;
        private readonly SubscriptionDbContext _dbContext;

        public DynamicSubscriptionService(MessageBus messageBus, SubscriptionDbContext dbContext)
        {
            _messageBus = messageBus;
            _dbContext = dbContext;
        }

        /// <summary>
        /// Creates ScriptOptions with all necessary references and imports for dynamic code execution.
        /// Includes support for Console, JSON serialization, and HTTP calls.
        /// </summary>
        private ScriptOptions CreateScriptOptions()
        {
            return ScriptOptions.Default
                .AddReferences(
                    typeof(Console).Assembly,
                    typeof(JsonSerializer).Assembly,
                    typeof(HttpClient).Assembly)
                .AddImports(
                    "System", 
                    "System.Threading.Tasks", 
                    "System.Text.Json",
                    "System.Net.Http",
                    "System.Text");
        }

        /// <summary>
        /// Validate that the code string can be compiled and executed.
        /// </summary>
        public async Task<(bool IsValid, string ErrorMessage)> ValidateExecutabilityAsync(string codeString)
        {
            if (string.IsNullOrWhiteSpace(codeString))
            {
                return (false, "Code string cannot be empty.");
            }

            try
            {
                // Prepare the same options used in RegisterHandler
                var options = CreateScriptOptions();

                // Create a dummy globals object for validation
                var testGlobals = new ScriptGlobals { Data = new { } };

                // Try to compile the script (without executing it)
                var script = CSharpScript.Create(codeString, options, typeof(ScriptGlobals));
                var compilation = script.Compile();

                if (compilation.Any(diagnostic => diagnostic.Severity == Microsoft.CodeAnalysis.DiagnosticSeverity.Error))
                {
                    var errors = string.Join("; ", compilation
                        .Where(d => d.Severity == Microsoft.CodeAnalysis.DiagnosticSeverity.Error)
                        .Select(d => d.GetMessage()));
                    return (false, $"Compilation errors: {errors}");
                }

                // Try to run the script with dummy data to ensure it executes
                await script.RunAsync(testGlobals);

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Validation failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Save subscription to the database and register the handler in-memory.
        /// </summary>
        public async Task<string> SubscribeDynamicAsync(DynamicSubscriptionRequest request)
        {
            // Validate executability before saving to database
            var (isValid, errorMessage) = await ValidateExecutabilityAsync(request.CodeString);
            if (!isValid)
            {
                throw new InvalidOperationException($"Code validation failed: {errorMessage}");
            }

            var entity = new DynamicSubscription
            {
                Topic = request.Topic,
                CodeString = request.CodeString,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.DynamicSubscriptions.Add(entity);
            await _dbContext.SaveChangesAsync();

            RegisterHandler(request);

            return $"Successfully saved, compiled and subscribed code to topic: '{request.Topic}'";
        }

        /// <summary>
        /// Register a dynamic handler for the given request without touching the database.
        /// Useful for boot-time loading.
        /// </summary>
        public void RegisterHandler(DynamicSubscriptionRequest request)
        {
            // Create the function wrapper
            Func<object, Task> dynamicHandler = async (inputData) =>
            {
                // Prepare the globals (pass the event data into the script context)
                var globals = new ScriptGlobals { Data = inputData };

                try
                {
                    // Configure the script engine with all necessary references
                    var options = CreateScriptOptions();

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
        }
    }
}

