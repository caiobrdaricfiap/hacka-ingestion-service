using FIAP.Ingestao.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FIAP.Ingestao.Infrastructure.Data;

public class IngestaoDbContext : DbContext
{
    public IngestaoDbContext(DbContextOptions<IngestaoDbContext> options) : base(options)
    {
    }

    public DbSet<SensorReading> SensorReadings => Set<SensorReading>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IngestaoDbContext).Assembly);
    }
}
