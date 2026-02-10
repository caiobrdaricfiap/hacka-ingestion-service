using FIAP.Ingestao.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FIAP.Ingestao.Infrastructure.Data.Configurations;

public class SensorReadingConfiguration : IEntityTypeConfiguration<SensorReading>
{
    public void Configure(EntityTypeBuilder<SensorReading> builder)
    {
        builder.ToTable("SensorReadings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.TalhaoId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Humidity)
            .IsRequired()
            .HasPrecision(5, 2);

        builder.Property(x => x.Temperature)
            .IsRequired()
            .HasPrecision(5, 2);

        builder.Property(x => x.Precipitation)
            .IsRequired()
            .HasPrecision(7, 2);

        builder.Property(x => x.RecordedAtUtc)
            .IsRequired();

        builder.Property(x => x.ReceivedAtUtc)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(x => x.CorrelationId)
            .IsRequired();

        builder.HasIndex(x => x.TalhaoId)
            .HasDatabaseName("IX_SensorReadings_TalhaoId");

        builder.HasIndex(x => new { x.TalhaoId, x.RecordedAtUtc })
            .HasDatabaseName("IX_SensorReadings_TalhaoId_RecordedAtUtc")
            .IsDescending(false, true);

        builder.HasIndex(x => x.CorrelationId)
            .HasDatabaseName("IX_SensorReadings_CorrelationId");
    }
}
