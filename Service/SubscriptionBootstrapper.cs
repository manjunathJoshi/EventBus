using EventBus.Data;
using EventBus.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EventBus.Service
{
    public static class SubscriptionBootstrapper
    {
        /// <summary>
        /// Initialize the application: apply migrations and load all active subscriptions from the database.
        /// Call this once on application startup.
        /// </summary>
        public static async Task InitializeAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<SubscriptionDbContext>();
            var dynamicService = scope.ServiceProvider.GetRequiredService<DynamicSubscriptionService>();

            // Apply EF Core migrations (creates DB and tables if needed)
            DatabaseMigrator.ApplyMigrations(db);

            // Load and register all active subscriptions
            await LoadSubscriptionsAsync(db, dynamicService);
        }

        /// <summary>
        /// Load all active dynamic subscriptions from the database and register them with the MessageBus.
        /// Only registers subscriptions that pass executability validation.
        /// </summary>
        private static async Task LoadSubscriptionsAsync(SubscriptionDbContext db, DynamicSubscriptionService dynamicService)
        {
            var activeSubscriptions = await db.DynamicSubscriptions
                .Where(s => s.IsActive)
                .ToListAsync();

            if (!activeSubscriptions.Any())
            {
                return;
            }

            foreach (DynamicSubscription sub in activeSubscriptions)
            {
                var request = new DynamicSubscriptionRequest
                {
                    Topic = sub.Topic,
                    CodeString = sub.CodeString
                };

                // Validate executability before registering
                var (isValid, errorMessage) = await dynamicService.ValidateExecutabilityAsync(sub.CodeString);
                if (!isValid)
                {
                    Console.WriteLine($"[Warning] Skipping subscription ID {sub.Id} for topic '{sub.Topic}': {errorMessage}");
                    // Optionally mark as inactive in the database
                    sub.IsActive = false;
                    continue;
                }

                dynamicService.RegisterHandler(request);
            }

            // Save any changes (e.g., marking invalid subscriptions as inactive)
            await db.SaveChangesAsync();
        }
    }
}

