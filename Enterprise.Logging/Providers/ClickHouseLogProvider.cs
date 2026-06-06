using Enterprise.Logging.Abstractions;
using Enterprise.Logging.Models;
using MongoDB.Bson;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Enterprise.Logging.Providers;

public sealed class ClickHouseLogProvider : ILogProvider
{
    private readonly ClickHouseOptions _options;
    private readonly HttpClient _httpClient;

    public ClickHouseLogProvider(ClickHouseOptions options)
    {
        _options = options;
        _httpClient = new HttpClient { BaseAddress = new Uri(options.HttpUrl) };

        if (!string.IsNullOrWhiteSpace(options.Username))
        {
            var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{options.Username}:{options.Password}"));
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", token);
        }
    }

    public async Task WriteAsync(LogEvent logEvent, CancellationToken cancellationToken = default)
    {
        var row = new
        {
            LogId = logEvent.LogId,
            TimestampUtc = logEvent.TimestampUtc.ToString("yyyy-MM-dd HH:mm:ss"),
            LogLevel = logEvent.LogLevel.ToString(),
            logEvent.Message,
            logEvent.EventType,
            logEvent.SourceApplication,
            logEvent.SourceModule,
            logEvent.Environment,
            UserId = logEvent.UserId ?? string.Empty,
            SessionId = logEvent.SessionId ?? string.Empty,
            CorrelationId = logEvent.CorrelationId ?? string.Empty,
            RequestId = logEvent.RequestId ?? string.Empty,
            logEvent.MachineName,
            logEvent.ThreadId,
            ExceptionMessage = logEvent.ExceptionMessage ?? string.Empty,
            StackTrace = logEvent.StackTrace ?? string.Empty,
            Metadata = logEvent.MetadataJson,
            DurationMs = logEvent.DurationMs ?? 0,
            IsSuccess = (logEvent.IsSuccess ?? false) ? 1 : 0,
            PayloadJson = logEvent.PayloadJson ?? string.Empty
        };

        var jsonEachRow = JsonSerializer.Serialize(row) + "\n";
        var query = $"INSERT INTO {_options.Database}.{_options.Table} FORMAT JSONEachRow";
        var content = new StringContent(query + "\n" + jsonEachRow, Encoding.UTF8, "text/plain");
        var response = await _httpClient.PostAsync("/", content, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public Task<List<BsonDocument>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
