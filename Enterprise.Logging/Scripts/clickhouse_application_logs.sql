CREATE DATABASE IF NOT EXISTS logging;

CREATE TABLE IF NOT EXISTS logging.application_logs
(
    LogId UUID,
    TimestampUtc DateTime,
    LogLevel String,
    Message String,
    EventType String,
    SourceApplication String,
    SourceModule String,
    Environment String,
    UserId String,
    SessionId String,
    CorrelationId String,
    RequestId String,
    MachineName String,
    ThreadId String,
    ExceptionMessage String,
    StackTrace String,
    Metadata String,
    DurationMs Int64,
    IsSuccess UInt8,
    PayloadJson String
)
ENGINE = MergeTree()
ORDER BY (TimestampUtc, LogLevel, SourceApplication);
