using Enterprise.Logging.Models;
using Enterprise.Logging.Services;
using Microsoft.Extensions.Configuration;


var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("logging.json", optional: false, reloadOnChange: true)
    .Build();

var options = configuration.GetSection("Logging").Get<LoggingOptions>() ?? new LoggingOptions();
var t = new LoggingOptions();

var logger = new EnterpriseLogger(options);

await logger.WriteAsync(new LogEvent
{
    LogLevel = LogLevelType.Event,
    Message = "Bronze ingestion notebook started.",
    EventType = "NOTEBOOK_START",
    SourceApplication = "Fabric-MCP",
    SourceModule = "BronzeIngestion",
    Environment = "Prod",
    UserId = "amit.saxena",
    SessionId = "sess-123",
    CorrelationId = "corr-456",
    RequestId = "req-789",
    IsSuccess = true,
    Metadata = new Dictionary<string, object?>
    {
        ["NotebookName"] = "Bronze_Load",
        ["PipelineName"] = "DailyIngestion",
        ["Layer"] = "Bronze",
        ["SourceSystem"] = "SystmOne"
    }
});

try
{
    throw new InvalidOperationException("Sample failure for testing logger.");
}
catch (Exception ex)
{
    await logger.ErrorAsync(
        message: "Bronze ingestion notebook failed.",
        exception: ex,
        eventType: "NOTEBOOK_FAILURE",
        metadata: new Dictionary<string, object?>
        {
            ["NotebookName"] = "Bronze_Load",
            ["Layer"] = "Bronze"
        });
}

Console.WriteLine("Logging completed.");
