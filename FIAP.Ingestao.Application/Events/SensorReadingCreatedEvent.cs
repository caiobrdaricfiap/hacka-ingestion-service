namespace FIAP.Ingestao.Application.Events;

public class SensorReadingCreatedEvent
{
    public Guid EventId { get; set; }
    public string EventType => "SensorReadingCreated";
    public string Version => "1.0";
    public string Source => "fiap-ingestao-api";
    public DateTime Timestamp { get; set; }
    public Guid CorrelationId { get; set; }

    public Guid ReadingId { get; set; }
    public string TalhaoId { get; set; } = string.Empty;
    public decimal Humidity { get; set; }
    public decimal Temperature { get; set; }
    public decimal Precipitation { get; set; }
    public DateTime RecordedAtUtc { get; set; }
    public DateTime ReceivedAtUtc { get; set; }
}
