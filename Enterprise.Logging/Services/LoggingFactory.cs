using Enterprise.Logging.Abstractions;
using Enterprise.Logging.Models;
using Enterprise.Logging.Providers;

namespace Enterprise.Logging.Services;

public static class LoggingFactory
{
    public static ILogProvider CreateProvider(LoggingOptions options)
    {
        return options.Provider.Trim().ToUpperInvariant() switch
        {
            "CONSOLE" => new ConsoleLogProvider(),
            "KQL" => new KqlLogProvider(options.Providers.KQL),
            "MONGODB" => new MongoLogProvider(options.Providers.MongoDB),
            "SQLSERVER" => new SqlServerLogProvider(options.Providers.SQLServer),
            "CLICKHOUSE" => new ClickHouseLogProvider(options.Providers.ClickHouse),
            _ => throw new NotSupportedException($"Logging provider '{options.Provider}' is not supported.")
        };
    }
}
