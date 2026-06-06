
namespace Enterprise.Logging.Models;

public sealed class LoggingOptions
{
    public bool EnableLogging { get; set; } = true;
    public string Provider { get; set; } = "Console";
    public List<LogLevelType> EnabledLevels { get; set; } = new()
    {
        LogLevelType.Information,
        LogLevelType.Warning,
        LogLevelType.Event,
        LogLevelType.Error,
        LogLevelType.Critical,
        LogLevelType.Trace
    };
    public ProviderOptions Providers { get; set; } = new();
}

public sealed class ProviderOptions
{
    public KqlOptions KQL { get; set; } = new();
    public MongoOptions MongoDB { get; set; } = new();
    public SqlServerOptions SQLServer { get; set; } = new();
    public ClickHouseOptions ClickHouse { get; set; } = new();
}

public sealed class KqlOptions
{
    public string ClusterUrl { get; set; } = string.Empty;
    public string Database { get; set; } = string.Empty;
    public string Table { get; set; } = "ApplicationLogs";
    public bool ManagedIdentity { get; set; } = true;
}

public sealed class MongoOptions
{
    public string ConnectionString { get; set; } = string.Empty;
    public string Database { get; set; } = "EnterpriseLogging";
    public string Collection { get; set; } = "ApplicationLogs";
}

public sealed class SqlServerOptions
{
    public string ConnectionString { get; set; } = string.Empty;
    public string Table { get; set; } = "ApplicationLogs";
}

public sealed class ClickHouseOptions
{
    public string HttpUrl { get; set; } = "http://localhost:8123";
    public string Database { get; set; } = "logging";
    public string Table { get; set; } = "application_logs";
    public string Username { get; set; } = "default";
    public string Password { get; set; } = string.Empty;
}
