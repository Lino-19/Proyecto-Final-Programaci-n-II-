using Excursiones.Domain.Entities;
using Excursiones.Infrastructure.Persistence.Configurations;
using Excursiones.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

namespace Excursiones.Infrastructure.Persistence.Context;

public class ExcursionesDbContext : DbContext
{
    public ExcursionesDbContext(DbContextOptions<ExcursionesDbContext> options) : base(options) { }

    public DbSet<Excursion> Excursiones => Set<Excursion>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Guia> Guias => Set<Guia>();
    public DbSet<Reserva> Reservas => Set<Reserva>();
    public DbSet<Participante> Participantes => Set<Participante>();
    public DbSet<Pago> Pagos => Set<Pago>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ExcursionConfiguration());
        modelBuilder.ApplyConfiguration(new ReservaConfiguration());
        modelBuilder.ApplyConfiguration(new PagoConfiguration());
        DatosInicialesSeeder.Seed(modelBuilder);
    }
}
