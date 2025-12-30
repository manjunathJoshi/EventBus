using EventBus.Data;
using EventBus.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EventBus.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Register storage/persistence services for dynamic subscriptions.
        /// Hides DbContext and connection details from Program.cs.
        /// </summary>
        public static IServiceCollection AddSubscriptionStorage(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<SubscriptionDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });

            return services;
        }

        /// <summary>
        /// Register all EventBus-related services in one place.
        /// Keeps Program.cs free from concrete service registrations.
        /// </summary>
        public static IServiceCollection AddEventBus(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Storage / DbContext
            services.AddSubscriptionStorage(configuration);

            // Core services
            services.AddSingleton<MessageBus>();
            services.AddScoped<DynamicSubscriptionService>();

            return services;
        }
    }
}

