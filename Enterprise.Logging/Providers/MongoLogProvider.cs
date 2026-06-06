using Enterprise.Logging.Abstractions;
using Enterprise.Logging.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Enterprise.Logging.Providers;

public sealed class MongoLogProvider : ILogProvider
{
    private readonly IMongoCollection<BsonDocument> _collection;

    public MongoLogProvider(MongoOptions options)
    {
        var client = new MongoClient(options.ConnectionString);
        var database = client.GetDatabase(options.Database);
        _collection = database.GetCollection<BsonDocument>(options.Collection);
    }

    public async Task WriteAsync(LogEvent logEvent, CancellationToken cancellationToken = default)
    {
        var document = new BsonDocument
    {
        { "logId", Guid.NewGuid().ToString() },

        { "timestampUtc", logEvent.TimestampUtc },
        { "logLevel", logEvent.LogLevel.ToString() },
        { "message", logEvent.Message },
        { "eventType", logEvent.EventType },
        { "sourceApplication", logEvent.SourceApplication },
        { "sourceModule", logEvent.SourceModule },
        { "environment", logEvent.Environment },
        { "userId", logEvent.UserId ?? string.Empty },
        { "sessionId", logEvent.SessionId ?? string.Empty },
        { "correlationId", logEvent.CorrelationId ?? string.Empty },
        { "requestId", logEvent.RequestId ?? string.Empty },
        { "machineName", logEvent.MachineName },
        { "threadId", logEvent.ThreadId },
        { "exceptionMessage", logEvent.ExceptionMessage ?? string.Empty },
        { "stackTrace", logEvent.StackTrace ?? string.Empty },
        { "metadata", BsonDocument.Parse(logEvent.MetadataJson ?? "{}") },
        { "durationMs", logEvent.DurationMs ?? 0 },
        { "isSuccess", logEvent.IsSuccess ?? false },
        { "payloadJson", logEvent.PayloadJson ?? string.Empty }
    };

        await _collection.InsertOneAsync(document, cancellationToken: cancellationToken);
    }

    public async Task<List<BsonDocument>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _collection.Find(FilterDefinition<BsonDocument>.Empty).ToListAsync(cancellationToken);
    }
}
