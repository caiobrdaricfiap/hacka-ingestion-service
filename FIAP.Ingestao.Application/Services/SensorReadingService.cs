using FIAP.Ingestao.Application.DTOs;
using FIAP.Ingestao.Application.Events;
using FIAP.Ingestao.Application.Interfaces;
using FIAP.Ingestao.Domain.Entities;
using FIAP.Ingestao.Domain.Interfaces;
using FIAP.Ingestao.Infrastructure.Messaging;
using Microsoft.Extensions.Logging;

namespace FIAP.Ingestao.Application.Services;

public class SensorReadingService : ISensorReadingService
{
    private readonly ISensorReadingRepository _repository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<SensorReadingService> _logger;

    public SensorReadingService(
        ISensorReadingRepository repository,
        IEventPublisher eventPublisher,
        ILogger<SensorReadingService> logger)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task<SensorReadingResponse> CreateAsync(CreateSensorReadingRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Creating sensor reading for talhao {TalhaoId}, CorrelationId: {CorrelationId}",
            request.TalhaoId,
            request.CorrelationId);

        var reading = new SensorReading(
            request.TalhaoId,
            request.Humidity,
            request.Temperature,
            request.Precipitation,
            request.RecordedAtUtc,
            request.CorrelationId);

        await _repository.AddAsync(reading, cancellationToken);

        _logger.LogInformation(
            "Sensor reading {ReadingId} persisted for talhao {TalhaoId}",
            reading.Id,
            reading.TalhaoId);

        var @event = new SensorReadingCreatedEvent
        {
            EventId = Guid.NewGuid(),
            Timestamp = DateTime.UtcNow,
            CorrelationId = reading.CorrelationId,
            ReadingId = reading.Id,
            TalhaoId = reading.TalhaoId,
            Humidity = reading.Humidity,
            Temperature = reading.Temperature,
            Precipitation = reading.Precipitation,
            RecordedAtUtc = reading.RecordedAtUtc,
            ReceivedAtUtc = reading.ReceivedAtUtc
        };

        await _eventPublisher.PublishAsync(@event, cancellationToken);

        _logger.LogInformation(
            "SensorReadingCreatedEvent {EventId} published for reading {ReadingId}",
            @event.EventId,
            reading.Id);

        return MapToResponse(reading);
    }

    public async Task<IEnumerable<SensorReadingResponse>> GetHistoryAsync(
        string talhaoId,
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken = default)
    {
        var readings = await _repository.GetByTalhaoIdAsync(talhaoId, from, to, cancellationToken);
        return readings.Select(MapToResponse);
    }

    public async Task<SensorReadingResponse?> GetLatestAsync(string talhaoId, CancellationToken cancellationToken = default)
    {
        var reading = await _repository.GetLatestByTalhaoIdAsync(talhaoId, cancellationToken);
        return reading is null ? null : MapToResponse(reading);
    }

    private static SensorReadingResponse MapToResponse(SensorReading reading)
    {
        return new SensorReadingResponse
        {
            Id = reading.Id,
            TalhaoId = reading.TalhaoId,
            Humidity = reading.Humidity,
            Temperature = reading.Temperature,
            Precipitation = reading.Precipitation,
            RecordedAtUtc = reading.RecordedAtUtc,
            ReceivedAtUtc = reading.ReceivedAtUtc,
            CorrelationId = reading.CorrelationId
        };
    }
}
