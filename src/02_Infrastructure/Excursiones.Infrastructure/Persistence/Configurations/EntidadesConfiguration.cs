using Excursiones.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Excursiones.Infrastructure.Persistence.Configurations;

public class ExcursionConfiguration : IEntityTypeConfiguration<Excursion>
{
    public void Configure(EntityTypeBuilder<Excursion> builder)
    {
        builder.Property(x => x.PrecioPorPersona).HasColumnType("decimal(18,2)");
        builder.HasOne(x => x.Guia).WithMany(g => g.Excursiones).HasForeignKey(x => x.GuiaId);
    }
}

public class ReservaConfiguration : IEntityTypeConfiguration<Reserva>
{
    public void Configure(EntityTypeBuilder<Reserva> builder)
    {
        builder.Property(x => x.PrecioUnitarioCongelado).HasColumnType("decimal(18,2)");
        builder.HasOne(x => x.Excursion).WithMany(e => e.Reservas).HasForeignKey(x => x.ExcursionId);
        builder.HasOne(x => x.Cliente).WithMany(c => c.Reservas).HasForeignKey(x => x.ClienteId);
        builder.HasMany(x => x.Participantes).WithOne(p => p.Reserva).HasForeignKey(p => p.ReservaId);
        builder.HasMany(x => x.Pagos).WithOne(pg => pg.Reserva).HasForeignKey(pg => pg.ReservaId);
    }
}

public class PagoConfiguration : IEntityTypeConfiguration<Pago>
{
    public void Configure(EntityTypeBuilder<Pago> builder)
    {
        builder.Property(x => x.Monto).HasColumnType("decimal(18,2)");
    }
}
