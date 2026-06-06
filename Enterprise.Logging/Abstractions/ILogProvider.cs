using Enterprise.Logging.Models;
using MongoDB.Bson;

namespace Enterprise.Logging.Abstractions;

public interface ILogProvider
{
    Task WriteAsync(LogEvent logEvent, CancellationToken cancellationToken = default);

    Task<List<BsonDocument>> GetAllAsync(CancellationToken cancellationToken = default);
}
