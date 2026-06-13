using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace backend;

public class StatusMonitorContext(DbContextOptions<StatusMonitorContext> options) : DbContext(options)
{
    public DbSet<Monitors> Monitors { get; set; }
    public DbSet<LogMonitor> LogMonitors { get; set; }
}

public class Monitors
{
    [Key]
    public string Url { get; set; } = "";
    public DateTime AddedAt { get; set; }
}

public class LogMonitor
{
    public int Id { get; set; }
    public int StatusCode { get; set; }
    public DateTime CheckedAt { get; set; }
    public int MonitorId { get; set; }
}
