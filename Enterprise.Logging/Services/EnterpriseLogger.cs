using Enterprise.Logging.Abstractions;
using Enterprise.Logging.Models;
using MongoDB.Bson;

namespace Enterprise.Logging.Services;

public sealed class EnterpriseLogger : IEnterpriseLogger
{
    private readonly LoggingOptions _options;
    private readonly ILogProvider _provider;

    public EnterpriseLogger(LoggingOptions options)
    {
        _options = options;
        _provider = LoggingFactory.CreateProvider(options);
    }

    public async Task WriteAsync(LogEvent logEvent, CancellationToken cancellationToken = default)
    {
        if (!_options.EnableLogging)
            return;

        if (!_options.EnabledLevels.Contains(logEvent.LogLevel))
            return;

        await _provider.WriteAsync(logEvent, cancellationToken);
    }

    public Task TraceAsync(string message, string eventType = "Trace", Dictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default)
        => WriteSimpleAsync(LogLevelType.Trace, message, eventType, metadata, cancellationToken);

    public Task InfoAsync(string message, string eventType = "Information", Dictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default)
        => WriteSimpleAsync(LogLevelType.Information, message, eventType, metadata, cancellationToken);

    public Task WarningAsync(string message, string eventType = "Warning", Dictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default)
        => WriteSimpleAsync(LogLevelType.Warning, message, eventType, metadata, cancellationToken);

    public Task EventAsync(string message, string eventType = "Event", Dictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default)
        => WriteSimpleAsync(LogLevelType.Event, message, eventType, metadata, cancellationToken);

    public Task ErrorAsync(string message, Exception? exception = null, string eventType = "Error", Dictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default)
    {
        var logEvent = new LogEvent
        {
            LogLevel = LogLevelType.Error,
            Message = message,
            EventType = eventType,
            ExceptionMessage = exception?.Message,
            StackTrace = exception?.ToString(),
            Metadata = metadata ?? new Dictionary<string, object?>(),
            IsSuccess = false
        };

        return WriteAsync(logEvent, cancellationToken);
    }

    private Task WriteSimpleAsync(LogLevelType level, string message, string eventType, Dictionary<string, object?>? metadata, CancellationToken cancellationToken)
    {
        var logEvent = new LogEvent
        {
            LogLevel = level,
            Message = message,
            EventType = eventType,
            Metadata = metadata ?? new Dictionary<string, object?>(),
            IsSuccess = level != LogLevelType.Error && level != LogLevelType.Critical
        };

        return WriteAsync(logEvent, cancellationToken);
    }

    public async Task<List<BsonDocument>> GetAllAsync( CancellationToken cancellationToken = default)
    {
        return await _provider.GetAllAsync(cancellationToken);
    }
}
