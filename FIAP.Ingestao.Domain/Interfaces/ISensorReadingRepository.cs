using FIAP.Ingestao.Domain.Entities;

namespace FIAP.Ingestao.Domain.Interfaces;

public interface ISensorReadingRepository
{
    Task<SensorReading?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<SensorReading?> GetLatestByTalhaoIdAsync(string talhaoId, CancellationToken cancellationToken = default);
    Task<IEnumerable<SensorReading>> GetByTalhaoIdAsync(
        string talhaoId,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default);
    Task AddAsync(SensorReading reading, CancellationToken cancellationToken = default);
}
