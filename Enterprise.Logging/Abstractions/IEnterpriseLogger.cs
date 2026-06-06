using Enterprise.Logging.Models;
using MongoDB.Bson;

namespace Enterprise.Logging.Abstractions;

public interface IEnterpriseLogger
{
    Task WriteAsync(LogEvent logEvent, CancellationToken cancellationToken = default);
    Task TraceAsync(string message, string eventType = "Trace", Dictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default);
    Task InfoAsync(string message, string eventType = "Information", Dictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default);
    Task WarningAsync(string message, string eventType = "Warning", Dictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default);
    Task EventAsync(string message, string eventType = "Event", Dictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default);
    Task ErrorAsync(string message, Exception? exception = null, string eventType = "Error", Dictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default);
    Task<List<BsonDocument>> GetAllAsync( CancellationToken cancellationToken = default);
}
