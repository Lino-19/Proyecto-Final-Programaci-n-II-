using Excursiones.Domain.Entities;
using Excursiones.Domain.Interfaces;
using Excursiones.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Excursiones.Infrastructure.Repositories;

public class GuiaRepository : IGuiaRepository
{
    private readonly ExcursionesDbContext _db;
    public GuiaRepository(ExcursionesDbContext db) => _db = db;

    public Task<List<Guia>> ListarAsync() => _db.Guias.OrderBy(g => g.NombreCompleto).ToListAsync();
    public Task<Guia?> ObtenerPorIdAsync(int id) => _db.Guias.FindAsync(id).AsTask();
    public Task AgregarAsync(Guia guia) => _db.Guias.AddAsync(guia).AsTask();
    public Task GuardarCambiosAsync() => _db.SaveChangesAsync();
}
