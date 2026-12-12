using Excursiones.Domain.Entities;
using Excursiones.Domain.Interfaces;
using Excursiones.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Excursiones.Infrastructure.Repositories;

public class ReservaRepository : IReservaRepository
{
    private readonly ExcursionesDbContext _db;
    public ReservaRepository(ExcursionesDbContext db) => _db = db;

    public Task<List<Reserva>> ListarCompletaAsync() =>
        _db.Reservas
            .Include(r => r.Excursion)
            .Include(r => r.Cliente)
            .Include(r => r.Participantes)
            .Include(r => r.Pagos)
            .OrderByDescending(r => r.FechaReserva)
            .ToListAsync();

    public Task<Reserva?> ObtenerPorIdCompletaAsync(int id) =>
        _db.Reservas
            .Include(r => r.Excursion)
            .Include(r => r.Cliente)
            .Include(r => r.Participantes)
            .Include(r => r.Pagos)
            .FirstOrDefaultAsync(r => r.Id == id);

    public Task AgregarAsync(Reserva reserva) => _db.Reservas.AddAsync(reserva).AsTask();
    public Task GuardarCambiosAsync() => _db.SaveChangesAsync();
}
