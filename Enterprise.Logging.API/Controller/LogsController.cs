using Enterprise.Logging.Abstractions;
using Enterprise.Logging.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Enterprise.Logging.API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogsController : ControllerBase
    {
        private readonly IEnterpriseLogger _logger;

        public LogsController(IEnterpriseLogger logger)
        {
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> SaveLog([FromBody] LogEvent logEvent,CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(logEvent.CorrelationId))
                {
                    logEvent.CorrelationId = Guid.NewGuid().ToString();
                }

                if (string.IsNullOrWhiteSpace(logEvent.SessionId))
                {
                    logEvent.SessionId = $"SESSION-{logEvent.CorrelationId}";
                }

                logEvent.TimestampUtc = DateTime.UtcNow;

                if (logEvent.LogId == Guid.Empty)
                {
                    logEvent.LogId = Guid.NewGuid();
                }

                await _logger.WriteAsync(logEvent, cancellationToken);

                return Ok(new
                {
                    Success = true,
                    Message = "Log saved successfully",
                    LogId = logEvent.LogId,
                    CorrelationId = logEvent.CorrelationId,
                    SessionId = logEvent.SessionId
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Error = ex.Message
                });
            }
        }

        [HttpGet("GetAllLogs")]
        public async Task<IActionResult> GetAllLogs(CancellationToken cancellationToken)
        {
            try
            {
                var logs = await _logger.GetAllAsync(cancellationToken);

                var data = logs.Select(x => BsonTypeMapper.MapToDotNetValue(x));

                return Ok(new
                {
                    Success = true,
                    Count = logs.Count,
                    Data = data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Error = ex.Message
                });
            }
        }
    }
}
