using Microsoft.EntityFrameworkCore;
using EventBus.Models;

namespace EventBus.Data
{
    public class SubscriptionDbContext : DbContext
    {
        public SubscriptionDbContext(DbContextOptions<SubscriptionDbContext> options)
            : base(options)
        {
        }

        public DbSet<DynamicSubscription> DynamicSubscriptions { get; set; }
    }
}


