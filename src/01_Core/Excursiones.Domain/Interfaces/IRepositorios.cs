using Excursiones.Domain.Entities;

namespace Excursiones.Domain.Interfaces;

public interface IExcursionRepository
{
    Task<List<Excursion>> ListarAsync();
    Task<Excursion?> ObtenerPorIdAsync(int id);
    Task AgregarAsync(Excursion excursion);
    Task GuardarCambiosAsync();
}

public interface IClienteRepository
{
    Task<List<Cliente>> ListarAsync();
    Task<Cliente?> ObtenerPorIdAsync(int id);
    Task AgregarAsync(Cliente cliente);
    Task GuardarCambiosAsync();
}

public interface IGuiaRepository
{
    Task<List<Guia>> ListarAsync();
    Task<Guia?> ObtenerPorIdAsync(int id);
    Task AgregarAsync(Guia guia);
    Task GuardarCambiosAsync();
}

public interface IReservaRepository
{
    Task<List<Reserva>> ListarCompletaAsync();
    Task<Reserva?> ObtenerPorIdCompletaAsync(int id);
    Task AgregarAsync(Reserva reserva);
    Task GuardarCambiosAsync();
}
