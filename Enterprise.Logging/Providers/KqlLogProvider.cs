using Enterprise.Logging.Abstractions;
using Enterprise.Logging.Models;
using Kusto.Data;
using Kusto.Ingest;
using MongoDB.Bson;
using System.Data;

namespace Enterprise.Logging.Providers;

public sealed class KqlLogProvider : ILogProvider
{
    private readonly KqlOptions _options;
    private readonly IKustoIngestClient _client;

    public KqlLogProvider(KqlOptions options)
    {
        _options = options;

        var connection = options.ManagedIdentity
            ? new KustoConnectionStringBuilder(options.ClusterUrl).WithAadSystemManagedIdentity()
            : new KustoConnectionStringBuilder(options.ClusterUrl);

        _client = KustoIngestFactory.CreateDirectIngestClient(connection);
    }

    public async Task WriteAsync(LogEvent logEvent, CancellationToken cancellationToken = default)
    {
        var table = new DataTable();
        table.Columns.Add("LogId", typeof(string));
        table.Columns.Add("TimestampUtc", typeof(DateTime));
        table.Columns.Add("LogLevel", typeof(string));
        table.Columns.Add("Message", typeof(string));
        table.Columns.Add("EventType", typeof(string));
        table.Columns.Add("SourceApplication", typeof(string));
        table.Columns.Add("SourceModule", typeof(string));
        table.Columns.Add("Environment", typeof(string));
        table.Columns.Add("UserId", typeof(string));
        table.Columns.Add("SessionId", typeof(string));
        table.Columns.Add("CorrelationId", typeof(string));
        table.Columns.Add("RequestId", typeof(string));
        table.Columns.Add("MachineName", typeof(string));
        table.Columns.Add("ThreadId", typeof(string));
        table.Columns.Add("ExceptionMessage", typeof(string));
        table.Columns.Add("StackTrace", typeof(string));
        table.Columns.Add("Metadata", typeof(string));
        table.Columns.Add("DurationMs", typeof(long));
        table.Columns.Add("IsSuccess", typeof(bool));
        table.Columns.Add("PayloadJson", typeof(string));

        table.Rows.Add(
            logEvent.LogId.ToString(),
            logEvent.TimestampUtc,
            logEvent.LogLevel.ToString(),
            logEvent.Message,
            logEvent.EventType,
            logEvent.SourceApplication,
            logEvent.SourceModule,
            logEvent.Environment,
            logEvent.UserId ?? string.Empty,
            logEvent.SessionId ?? string.Empty,
            logEvent.CorrelationId ?? string.Empty,
            logEvent.RequestId ?? string.Empty,
            logEvent.MachineName,
            logEvent.ThreadId,
            logEvent.ExceptionMessage ?? string.Empty,
            logEvent.StackTrace ?? string.Empty,
            logEvent.MetadataJson,
            logEvent.DurationMs ?? 0,
            logEvent.IsSuccess ?? false,
            logEvent.PayloadJson ?? string.Empty
        );

        var properties = new KustoIngestionProperties(_options.Database, _options.Table)
        {
            Format = Kusto.Data.Common.DataSourceFormat.csv
        };

        await _client.IngestFromDataReaderAsync(table.CreateDataReader(), properties);
    }

    public Task<List<BsonDocument>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
