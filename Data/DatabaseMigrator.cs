using Microsoft.EntityFrameworkCore;

namespace EventBus.Data
{
    public static class DatabaseMigrator
    {
        /// <summary>
        /// Apply EF Core migrations to ensure the database and schema are up to date.
        /// </summary>
        public static void ApplyMigrations(SubscriptionDbContext dbContext)
        {
            dbContext.Database.Migrate();
        }
    }
}

