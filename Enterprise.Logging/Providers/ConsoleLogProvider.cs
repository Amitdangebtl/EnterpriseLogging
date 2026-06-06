using Enterprise.Logging.Abstractions;
using Enterprise.Logging.Models;
using MongoDB.Bson;
using System.Text.Json;

namespace Enterprise.Logging.Providers;

public sealed class ConsoleLogProvider : ILogProvider
{
    public Task WriteAsync(LogEvent logEvent, CancellationToken cancellationToken = default)
    {
        Console.WriteLine(JsonSerializer.Serialize(logEvent, new JsonSerializerOptions { WriteIndented = false }));
        return Task.CompletedTask;
    }

    public Task<List<BsonDocument>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
