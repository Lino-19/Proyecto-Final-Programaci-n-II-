using Excursiones.Domain.Entities;
using Excursiones.Domain.Interfaces;
using Excursiones.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Excursiones.Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly ExcursionesDbContext _db;
    public ClienteRepository(ExcursionesDbContext db) => _db = db;

    public Task<List<Cliente>> ListarAsync() =>
        _db.Clientes.Include(c => c.Reservas).OrderBy(c => c.NombreCompleto).ToListAsync();

    public Task<Cliente?> ObtenerPorIdAsync(int id) => _db.Clientes.FindAsync(id).AsTask();
    public Task AgregarAsync(Cliente cliente) => _db.Clientes.AddAsync(cliente).AsTask();
    public Task GuardarCambiosAsync() => _db.SaveChangesAsync();
}
