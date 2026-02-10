using FIAP.Ingestao.Application.DTOs;
using FIAP.Ingestao.Application.Interfaces;
using FIAP.Ingestao.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace FIAP.Ingestao.API.Controllers;

[ApiController]
[Route("api/v1/sensor-readings")]
[Produces("application/json")]
public class SensorReadingsController : ControllerBase
{
    private readonly ISensorReadingService _service;
    private readonly ILogger<SensorReadingsController> _logger;
    private readonly IConfiguration _configuration;

    public SensorReadingsController(
        ISensorReadingService service,
        ILogger<SensorReadingsController> logger,
        IConfiguration configuration)
    {
        _service = service;
        _logger = logger;
        _configuration = configuration;
    }

    /// <summary>
    /// Registra uma nova leitura de sensor
    /// </summary>
    /// <param name="request">Dados da leitura</param>
    /// <param name="cancellationToken">Token de cancelamento</param>
    /// <returns>Dados da leitura registrada</returns>
    [HttpPost]
    [ProducesResponseType(typeof(SensorReadingResponse), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Post(
        [FromBody] CreateSensorReadingRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!ValidateApiKey())
        {
            _logger.LogWarning("Invalid or missing API key");
            return Unauthorized(new { error = "Invalid or missing API key" });
        }

        try
        {
            _logger.LogInformation(
                "Received sensor reading for talhao {TalhaoId}",
                request.TalhaoId);

            var response = await _service.CreateAsync(request, cancellationToken);

            return Accepted(response);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain validation error");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Obtém histórico de leituras por talhão
    /// </summary>
    /// <param name="talhaoId">ID do talhão</param>
    /// <param name="from">Data inicial (opcional)</param>
    /// <param name="to">Data final (opcional)</param>
    /// <param name="cancellationToken">Token de cancelamento</param>
    /// <returns>Lista de leituras</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SensorReadingResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetHistory(
        [FromQuery] string talhaoId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(talhaoId))
        {
            return BadRequest(new { error = "talhaoId is required" });
        }

        var readings = await _service.GetHistoryAsync(talhaoId, from, to, cancellationToken);
        return Ok(readings);
    }

    /// <summary>
    /// Obtém a última leitura de um talhão
    /// </summary>
    /// <param name="talhaoId">ID do talhão</param>
    /// <param name="cancellationToken">Token de cancelamento</param>
    /// <returns>Última leitura do talhão</returns>
    [HttpGet("latest")]
    [ProducesResponseType(typeof(SensorReadingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetLatest(
        [FromQuery] string talhaoId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(talhaoId))
        {
            return BadRequest(new { error = "talhaoId is required" });
        }

        var reading = await _service.GetLatestAsync(talhaoId, cancellationToken);

        if (reading is null)
        {
            return NotFound(new { error = $"No readings found for talhao {talhaoId}" });
        }

        return Ok(reading);
    }

    private bool ValidateApiKey()
    {
        var expectedApiKey = _configuration["SENSOR_API_KEY"]
            ?? Environment.GetEnvironmentVariable("SENSOR_API_KEY");

        if (string.IsNullOrEmpty(expectedApiKey))
        {
            return true;
        }

        if (!Request.Headers.TryGetValue("X-API-KEY", out var providedApiKey))
        {
            return false;
        }

        return expectedApiKey == providedApiKey.ToString();
    }
}
