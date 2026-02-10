using FIAP.Ingestao.Application.DTOs;
using FIAP.Ingestao.Application.Events;
using FIAP.Ingestao.Application.Services;
using FIAP.Ingestao.Domain.Entities;
using FIAP.Ingestao.Domain.Exceptions;
using FIAP.Ingestao.Domain.Interfaces;
using FIAP.Ingestao.Infrastructure.Messaging;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace FIAP.Ingestao.UnitTests.Application;

public class SensorReadingServiceTests
{
    private readonly Mock<ISensorReadingRepository> _mockRepository;
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly Mock<ILogger<SensorReadingService>> _mockLogger;
    private readonly SensorReadingService _service;

    public SensorReadingServiceTests()
    {
        _mockRepository = new Mock<ISensorReadingRepository>();
        _mockEventPublisher = new Mock<IEventPublisher>();
        _mockLogger = new Mock<ILogger<SensorReadingService>>();
        _service = new SensorReadingService(
            _mockRepository.Object,
            _mockEventPublisher.Object,
            _mockLogger.Object);
    }

    [Fact]
    public async Task CreateAsync_WithValidData_PersistsAndPublishesEvent()
    {
        // Arrange
        var request = CreateValidRequest();

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.TalhaoId.Should().Be(request.TalhaoId);
        result.Humidity.Should().Be(request.Humidity);
        result.Temperature.Should().Be(request.Temperature);
        result.Precipitation.Should().Be(request.Precipitation);

        _mockRepository.Verify(x => x.AddAsync(
            It.Is<SensorReading>(r =>
                r.TalhaoId == request.TalhaoId &&
                r.Humidity == request.Humidity &&
                r.Temperature == request.Temperature),
            It.IsAny<CancellationToken>()), Times.Once);

        _mockEventPublisher.Verify(x => x.PublishAsync(
            It.Is<SensorReadingCreatedEvent>(e =>
                e.TalhaoId == request.TalhaoId &&
                e.Humidity == request.Humidity),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithInvalidHumidity_ThrowsDomainException()
    {
        // Arrange
        var request = CreateValidRequest();
        request.Humidity = 150;

        // Act
        var act = () => _service.CreateAsync(request);

        // Assert
        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("*Humidity*");

        _mockRepository.Verify(x => x.AddAsync(
            It.IsAny<SensorReading>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenInvalidData_DoesNotPublishEvent()
    {
        // Arrange
        var request = CreateValidRequest();
        request.Temperature = 100;

        // Act
        var act = () => _service.CreateAsync(request);

        // Assert
        await act.Should().ThrowAsync<DomainException>();

        _mockEventPublisher.Verify(x => x.PublishAsync(
            It.IsAny<SensorReadingCreatedEvent>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WithCorrelationId_UsesProvidedCorrelationId()
    {
        // Arrange
        var request = CreateValidRequest();
        var correlationId = Guid.NewGuid();
        request.CorrelationId = correlationId;

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        result.CorrelationId.Should().Be(correlationId);

        _mockEventPublisher.Verify(x => x.PublishAsync(
            It.Is<SensorReadingCreatedEvent>(e => e.CorrelationId == correlationId),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetHistoryAsync_ReturnsReadingsFromRepository()
    {
        // Arrange
        var talhaoId = "talhao-001";
        var readings = new List<SensorReading>
        {
            new SensorReading(talhaoId, 50, 25, 0, DateTime.UtcNow.AddHours(-1)),
            new SensorReading(talhaoId, 55, 26, 1, DateTime.UtcNow.AddHours(-2))
        };

        _mockRepository.Setup(x => x.GetByTalhaoIdAsync(
            talhaoId,
            It.IsAny<DateTime?>(),
            It.IsAny<DateTime?>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(readings);

        // Act
        var result = await _service.GetHistoryAsync(talhaoId, null, null);

        // Assert
        result.Should().HaveCount(2);
        result.All(r => r.TalhaoId == talhaoId).Should().BeTrue();
    }

    [Fact]
    public async Task GetLatestAsync_WhenReadingExists_ReturnsReading()
    {
        // Arrange
        var talhaoId = "talhao-001";
        var reading = new SensorReading(talhaoId, 50, 25, 0, DateTime.UtcNow);

        _mockRepository.Setup(x => x.GetLatestByTalhaoIdAsync(talhaoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reading);

        // Act
        var result = await _service.GetLatestAsync(talhaoId);

        // Assert
        result.Should().NotBeNull();
        result!.TalhaoId.Should().Be(talhaoId);
    }

    [Fact]
    public async Task GetLatestAsync_WhenNoReadingExists_ReturnsNull()
    {
        // Arrange
        var talhaoId = "talhao-001";

        _mockRepository.Setup(x => x.GetLatestByTalhaoIdAsync(talhaoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((SensorReading?)null);

        // Act
        var result = await _service.GetLatestAsync(talhaoId);

        // Assert
        result.Should().BeNull();
    }

    private static CreateSensorReadingRequest CreateValidRequest() => new()
    {
        TalhaoId = "talhao-001",
        Humidity = 65.5m,
        Temperature = 28.0m,
        Precipitation = 10.5m,
        RecordedAtUtc = DateTime.UtcNow.AddMinutes(-1)
    };
}
