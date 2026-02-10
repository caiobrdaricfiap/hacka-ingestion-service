using FIAP.Ingestao.Domain.Entities;
using FIAP.Ingestao.Domain.Interfaces;
using FIAP.Ingestao.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FIAP.Ingestao.Infrastructure.Repositories;

public class SensorReadingRepository : ISensorReadingRepository
{
    private readonly IngestaoDbContext _context;

    public SensorReadingRepository(IngestaoDbContext context)
    {
        _context = context;
    }

    public async Task<SensorReading?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.SensorReadings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<SensorReading?> GetLatestByTalhaoIdAsync(string talhaoId, CancellationToken cancellationToken = default)
    {
        return await _context.SensorReadings
            .AsNoTracking()
            .Where(x => x.TalhaoId == talhaoId)
            .OrderByDescending(x => x.RecordedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<SensorReading>> GetByTalhaoIdAsync(
        string talhaoId,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.SensorReadings
            .AsNoTracking()
            .Where(x => x.TalhaoId == talhaoId);

        if (from.HasValue)
            query = query.Where(x => x.RecordedAtUtc >= from.Value);

        if (to.HasValue)
            query = query.Where(x => x.RecordedAtUtc <= to.Value);

        return await query
            .OrderByDescending(x => x.RecordedAtUtc)
            .Take(1000)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(SensorReading reading, CancellationToken cancellationToken = default)
    {
        await _context.SensorReadings.AddAsync(reading, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
