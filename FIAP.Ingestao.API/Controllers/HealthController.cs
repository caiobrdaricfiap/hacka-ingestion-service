using FIAP.Ingestao.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FIAP.Ingestao.API.Controllers;

[ApiController]
[Route("api/v1/health")]
public class HealthController : ControllerBase
{
    private readonly IngestaoDbContext _dbContext;
    private readonly ILogger<HealthController> _logger;

    public HealthController(
        IngestaoDbContext dbContext,
        ILogger<HealthController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Health check básico
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "healthy",
            timestamp = DateTime.UtcNow,
            service = "fiap-ingestao-api"
        });
    }

    /// <summary>
    /// Health check completo com verificação de dependências
    /// </summary>
    [HttpGet("ready")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetReady(CancellationToken cancellationToken)
    {
        var checks = new Dictionary<string, string>();

        try
        {
            await _dbContext.Database.CanConnectAsync(cancellationToken);
            checks["database"] = "connected";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database health check failed");
            checks["database"] = "disconnected";
            return StatusCode(503, new
            {
                status = "not ready",
                timestamp = DateTime.UtcNow,
                checks
            });
        }

        return Ok(new
        {
            status = "ready",
            timestamp = DateTime.UtcNow,
            checks
        });
    }
}
