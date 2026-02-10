namespace FIAP.Ingestao.Application.DTOs;

public class SensorReadingResponse
{
    public Guid Id { get; set; }
    public string TalhaoId { get; set; } = string.Empty;
    public decimal Humidity { get; set; }
    public decimal Temperature { get; set; }
    public decimal Precipitation { get; set; }
    public DateTime RecordedAtUtc { get; set; }
    public DateTime ReceivedAtUtc { get; set; }
    public Guid CorrelationId { get; set; }
}
