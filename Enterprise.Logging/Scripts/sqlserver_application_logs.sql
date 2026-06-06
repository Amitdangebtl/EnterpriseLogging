CREATE TABLE dbo.ApplicationLogs
(
    LogId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    TimestampUtc DATETIME2(7) NOT NULL,
    LogLevel NVARCHAR(50) NOT NULL,
    Message NVARCHAR(MAX) NOT NULL,
    EventType NVARCHAR(200) NULL,
    SourceApplication NVARCHAR(200) NULL,
    SourceModule NVARCHAR(200) NULL,
    Environment NVARCHAR(100) NULL,
    UserId NVARCHAR(200) NULL,
    SessionId NVARCHAR(200) NULL,
    CorrelationId NVARCHAR(200) NULL,
    RequestId NVARCHAR(200) NULL,
    MachineName NVARCHAR(200) NULL,
    ThreadId NVARCHAR(100) NULL,
    ExceptionMessage NVARCHAR(MAX) NULL,
    StackTrace NVARCHAR(MAX) NULL,
    Metadata NVARCHAR(MAX) NULL,
    DurationMs BIGINT NULL,
    IsSuccess BIT NULL,
    PayloadJson NVARCHAR(MAX) NULL
);

CREATE INDEX IX_ApplicationLogs_TimestampUtc ON dbo.ApplicationLogs(TimestampUtc);
CREATE INDEX IX_ApplicationLogs_LogLevel ON dbo.ApplicationLogs(LogLevel);
CREATE INDEX IX_ApplicationLogs_CorrelationId ON dbo.ApplicationLogs(CorrelationId);
