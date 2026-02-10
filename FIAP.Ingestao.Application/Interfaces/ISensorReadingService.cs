using FIAP.Ingestao.Application.DTOs;

namespace FIAP.Ingestao.Application.Interfaces;

public interface ISensorReadingService
{
    Task<SensorReadingResponse> CreateAsync(CreateSensorReadingRequest request, CancellationToken cancellationToken = default);
    Task<IEnumerable<SensorReadingResponse>> GetHistoryAsync(string talhaoId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default);
    Task<SensorReadingResponse?> GetLatestAsync(string talhaoId, CancellationToken cancellationToken = default);
}
