using Enterprise.Logging.Abstractions;
using Enterprise.Logging.Models;
using Microsoft.Data.SqlClient;
using MongoDB.Bson;

namespace Enterprise.Logging.Providers;

public sealed class SqlServerLogProvider : ILogProvider
{
    private readonly SqlServerOptions _options;

    public SqlServerLogProvider(SqlServerOptions options)
    {
        _options = options;
    }

    public async Task WriteAsync(LogEvent logEvent, CancellationToken cancellationToken = default)
    {
        var sql = $@"
INSERT INTO {_options.Table}
(
    LogId, TimestampUtc, LogLevel, Message, EventType, SourceApplication, SourceModule,
    Environment, UserId, SessionId, CorrelationId, RequestId, MachineName, ThreadId,
    ExceptionMessage, StackTrace, Metadata, DurationMs, IsSuccess, PayloadJson
)
VALUES
(
    @LogId, @TimestampUtc, @LogLevel, @Message, @EventType, @SourceApplication, @SourceModule,
    @Environment, @UserId, @SessionId, @CorrelationId, @RequestId, @MachineName, @ThreadId,
    @ExceptionMessage, @StackTrace, @Metadata, @DurationMs, @IsSuccess, @PayloadJson
);";

        await using var connection = new SqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@LogId", logEvent.LogId);
        command.Parameters.AddWithValue("@TimestampUtc", logEvent.TimestampUtc);
        command.Parameters.AddWithValue("@LogLevel", logEvent.LogLevel.ToString());
        command.Parameters.AddWithValue("@Message", logEvent.Message);
        command.Parameters.AddWithValue("@EventType", logEvent.EventType);
        command.Parameters.AddWithValue("@SourceApplication", logEvent.SourceApplication);
        command.Parameters.AddWithValue("@SourceModule", logEvent.SourceModule);
        command.Parameters.AddWithValue("@Environment", logEvent.Environment);
        command.Parameters.AddWithValue("@UserId", (object?)logEvent.UserId ?? DBNull.Value);
        command.Parameters.AddWithValue("@SessionId", (object?)logEvent.SessionId ?? DBNull.Value);
        command.Parameters.AddWithValue("@CorrelationId", (object?)logEvent.CorrelationId ?? DBNull.Value);
        command.Parameters.AddWithValue("@RequestId", (object?)logEvent.RequestId ?? DBNull.Value);
        command.Parameters.AddWithValue("@MachineName", logEvent.MachineName);
        command.Parameters.AddWithValue("@ThreadId", logEvent.ThreadId);
        command.Parameters.AddWithValue("@ExceptionMessage", (object?)logEvent.ExceptionMessage ?? DBNull.Value);
        command.Parameters.AddWithValue("@StackTrace", (object?)logEvent.StackTrace ?? DBNull.Value);
        command.Parameters.AddWithValue("@Metadata", logEvent.MetadataJson);
        command.Parameters.AddWithValue("@DurationMs", (object?)logEvent.DurationMs ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsSuccess", (object?)logEvent.IsSuccess ?? DBNull.Value);
        command.Parameters.AddWithValue("@PayloadJson", (object?)logEvent.PayloadJson ?? DBNull.Value);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public Task<List<BsonDocument>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
