using FIAP.Ingestao.Domain.Entities;
using FIAP.Ingestao.Domain.Exceptions;
using FluentAssertions;

namespace FIAP.Ingestao.UnitTests.Domain;

public class SensorReadingTests
{
    [Fact]
    public void Create_WithValidData_SetsAllProperties()
    {
        // Arrange
        var talhaoId = "talhao-001";
        var humidity = 65.5m;
        var temperature = 28.0m;
        var precipitation = 10.5m;
        var recordedAtUtc = DateTime.UtcNow.AddMinutes(-1);

        // Act
        var reading = new SensorReading(talhaoId, humidity, temperature, precipitation, recordedAtUtc);

        // Assert
        reading.Id.Should().NotBeEmpty();
        reading.TalhaoId.Should().Be(talhaoId);
        reading.Humidity.Should().Be(humidity);
        reading.Temperature.Should().Be(temperature);
        reading.Precipitation.Should().Be(precipitation);
        reading.RecordedAtUtc.Should().Be(recordedAtUtc);
        reading.ReceivedAtUtc.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        reading.CorrelationId.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_WithCorrelationId_UsesProvidedCorrelationId()
    {
        // Arrange
        var correlationId = Guid.NewGuid();

        // Act
        var reading = new SensorReading("talhao-001", 50, 25, 0, DateTime.UtcNow, correlationId);

        // Assert
        reading.CorrelationId.Should().Be(correlationId);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithEmptyTalhaoId_ThrowsDomainException(string? talhaoId)
    {
        // Arrange & Act
        var act = () => new SensorReading(talhaoId!, 50, 25, 0, DateTime.UtcNow);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("*TalhaoId*");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    [InlineData(-50)]
    [InlineData(200)]
    public void Create_WithInvalidHumidity_ThrowsDomainException(decimal humidity)
    {
        // Arrange & Act
        var act = () => new SensorReading("talhao-001", humidity, 25, 0, DateTime.UtcNow);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("*Humidity*");
    }

    [Theory]
    [InlineData(-51)]
    [InlineData(81)]
    [InlineData(-100)]
    [InlineData(150)]
    public void Create_WithInvalidTemperature_ThrowsDomainException(decimal temperature)
    {
        // Arrange & Act
        var act = () => new SensorReading("talhao-001", 50, temperature, 0, DateTime.UtcNow);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("*Temperature*");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-0.1)]
    [InlineData(-100)]
    public void Create_WithNegativePrecipitation_ThrowsDomainException(decimal precipitation)
    {
        // Arrange & Act
        var act = () => new SensorReading("talhao-001", 50, 25, precipitation, DateTime.UtcNow);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("*Precipitation*");
    }

    [Fact]
    public void Create_WithFutureRecordedAt_ThrowsDomainException()
    {
        // Arrange
        var futureDate = DateTime.UtcNow.AddMinutes(10);

        // Act
        var act = () => new SensorReading("talhao-001", 50, 25, 0, futureDate);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("*RecordedAtUtc*future*");
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(100, 80)]
    [InlineData(0, -50)]
    [InlineData(50, 25)]
    public void Create_WithBoundaryValues_Succeeds(decimal humidity, decimal temperature)
    {
        // Arrange & Act
        var reading = new SensorReading("talhao-001", humidity, temperature, 0, DateTime.UtcNow);

        // Assert
        reading.Humidity.Should().Be(humidity);
        reading.Temperature.Should().Be(temperature);
    }
}
