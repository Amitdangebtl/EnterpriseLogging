using System.Text.Json;

namespace Enterprise.Logging.Models;

public sealed class LogEvent
{
    public Guid LogId { get; set; } = Guid.NewGuid();
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    public LogLevelType LogLevel { get; set; } = LogLevelType.Information;
    public string Message { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string SourceApplication { get; set; } = string.Empty;
    public string SourceModule { get; set; } = string.Empty;
    public string Environment { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public string? SessionId { get; set; }
    public string? CorrelationId { get; set; }
    public string? RequestId { get; set; }

    public string MachineName { get; set; } = System.Environment.MachineName;

    public string ThreadId { get; set; } = System.Environment.CurrentManagedThreadId.ToString();
    public string? ExceptionMessage { get; set; }
    public string? StackTrace { get; set; }
    public Dictionary<string, object?> Metadata { get; set; } = new();
    public long? DurationMs { get; set; }
    public bool? IsSuccess { get; set; }
    public string? PayloadJson { get; set; }

    public string MetadataJson => JsonSerializer.Serialize(Metadata);

    public static LogEvent FromException(Exception ex, string message, string sourceApplication, string sourceModule)
    {
        return new LogEvent
        {
            LogLevel = LogLevelType.Error,
            Message = message,
            EventType = "Exception",
            SourceApplication = sourceApplication,
            SourceModule = sourceModule,
            ExceptionMessage = ex.Message,
            StackTrace = ex.ToString(),
            IsSuccess = false
        };
    }
}
