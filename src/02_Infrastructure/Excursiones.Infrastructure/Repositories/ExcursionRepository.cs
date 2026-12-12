using Excursiones.Domain.Entities;
using Excursiones.Domain.Interfaces;
using Excursiones.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Excursiones.Infrastructure.Repositories;

public class ExcursionRepository : IExcursionRepository
{
    private readonly ExcursionesDbContext _db;
    public ExcursionRepository(ExcursionesDbContext db) => _db = db;

    public Task<List<Excursion>> ListarAsync() =>
        _db.Excursiones.Include(e => e.Guia).OrderBy(e => e.FechaSalida).ToListAsync();

    public Task<Excursion?> ObtenerPorIdAsync(int id) =>
        _db.Excursiones.Include(e => e.Guia).FirstOrDefaultAsync(e => e.Id == id);

    public Task AgregarAsync(Excursion excursion) => _db.Excursiones.AddAsync(excursion).AsTask();
    public Task GuardarCambiosAsync() => _db.SaveChangesAsync();
}
