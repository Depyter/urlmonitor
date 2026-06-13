using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Contexts;

public class StatusMonitorContext(DbContextOptions<StatusMonitorContext> options) : DbContext(options)
{
    public DbSet<Monitors> Monitors { get; set; }
    public DbSet<LogMonitor> LogMonitors { get; set; }
}
