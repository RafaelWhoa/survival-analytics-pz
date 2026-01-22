using Microsoft.EntityFrameworkCore;

namespace SurvivalAnalyticsAPI.Persistence
{
    public class AnalyticsDbContext : DbContext
    {
        public DbSet<GameEvent> Events => Set<GameEvent>();

        public AnalyticsDbContext(DbContextOptions<AnalyticsDbContext> options) : base(options)
        {
        }
    }
}
