using FIAP.Ingestao.Domain.Exceptions;

namespace FIAP.Ingestao.Domain.Entities;

public class SensorReading
{
    public Guid Id { get; private set; }
    public string TalhaoId { get; private set; } = string.Empty;
    public decimal Humidity { get; private set; }
    public decimal Temperature { get; private set; }
    public decimal Precipitation { get; private set; }
    public DateTime RecordedAtUtc { get; private set; }
    public DateTime ReceivedAtUtc { get; private set; }
    public Guid CorrelationId { get; private set; }

    private SensorReading() { }

    public SensorReading(
        string talhaoId,
        decimal humidity,
        decimal temperature,
        decimal precipitation,
        DateTime recordedAtUtc,
        Guid? correlationId = null)
    {
        Id = Guid.NewGuid();
        TalhaoId = talhaoId;
        Humidity = humidity;
        Temperature = temperature;
        Precipitation = precipitation;
        RecordedAtUtc = recordedAtUtc;
        ReceivedAtUtc = DateTime.UtcNow;
        CorrelationId = correlationId ?? Guid.NewGuid();

        Validate();
    }

    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(TalhaoId))
            throw new DomainException("TalhaoId is required");

        if (Humidity < 0 || Humidity > 100)
            throw new DomainException("Humidity must be between 0 and 100");

        if (Temperature < -50 || Temperature > 80)
            throw new DomainException("Temperature must be between -50 and 80");

        if (Precipitation < 0)
            throw new DomainException("Precipitation must be greater than or equal to 0");

        if (RecordedAtUtc > DateTime.UtcNow.AddMinutes(5))
            throw new DomainException("RecordedAtUtc cannot be in the future");
    }
}
