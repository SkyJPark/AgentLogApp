using AgentLogApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AgentLogApp.Data
{    
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<ExchangeRateModel> Exchanges { get; set; } 
        public DbSet<DbInfoModel> DbInfos { get; set; }
        public DbSet<DbAgentInfoModel> DbAgentInfos { get; set; }
        public DbSet<AgentJobHistoryModel> AgentJobHistories { get; set; }
        public DbSet<DbMemoryModel> DbMemories { get; set; }
        public DbSet<DbMemoryHistoryModel> DbMemoryHistories { get; set; }
        public DbSet<HealthCheckModel> HealthChecks { get; set; }
    }
}
