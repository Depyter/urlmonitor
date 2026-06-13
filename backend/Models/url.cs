using System.ComponentModel.DataAnnotations;

namespace backend.Models;

public class Monitors
{
    [Key]
    [MaxLength(100)]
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
