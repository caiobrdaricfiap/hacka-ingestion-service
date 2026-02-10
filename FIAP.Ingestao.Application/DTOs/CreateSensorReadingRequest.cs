using System.ComponentModel.DataAnnotations;

namespace FIAP.Ingestao.Application.DTOs;

public class CreateSensorReadingRequest
{
    [Required(ErrorMessage = "TalhaoId is required")]
    public string TalhaoId { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "Humidity must be between 0 and 100")]
    public decimal Humidity { get; set; }

    [Range(-50, 80, ErrorMessage = "Temperature must be between -50 and 80")]
    public decimal Temperature { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Precipitation must be greater than or equal to 0")]
    public decimal Precipitation { get; set; }

    [Required(ErrorMessage = "RecordedAtUtc is required")]
    public DateTime RecordedAtUtc { get; set; }

    public Guid? CorrelationId { get; set; }
}
