using Excursiones.Application.DTOs;
using Excursiones.Application.Mappers;
using Excursiones.Domain.Entities;
using Excursiones.Domain.Exceptions;
using Excursiones.Domain.Interfaces;

namespace Excursiones.Application.Services;

public class OperacionAcuaticaService
{
    private readonly IExcursionRepository _excursiones;
    private readonly IClienteRepository _clientes;
    private readonly IGuiaRepository _guias;
    private readonly IReservaRepository _reservas;

    public OperacionAcuaticaService(
        IExcursionRepository excursiones,
        IClienteRepository clientes,
        IGuiaRepository guias,
        IReservaRepository reservas)
    {
        _excursiones = excursiones;
        _clientes = clientes;
        _guias = guias;
        _reservas = reservas;
    }

    public async Task<List<ExcursionResumenDto>> ListarExcursionesAsync()
    {
        var lista = await _excursiones.ListarAsync();
        return lista.Select(e => e.ToDto()).ToList();
    }

    public async Task<int> CrearExcursionAsync(CrearExcursionDto dto)
    {
        var guia = await _guias.ObtenerPorIdAsync(dto.GuiaId)
            ?? throw new ReglaNegocioException("El guía seleccionado no existe.");

        var excursion = new Excursion(
            dto.Titulo, dto.Ubicacion, dto.PuntoEncuentro, dto.Categoria,
            dto.FechaSalida, dto.DuracionHoras, dto.PrecioPorPersona, dto.CupoMaximo, guia.Id
        );

        await _excursiones.AgregarAsync(excursion);
        await _excursiones.GuardarCambiosAsync();
        return excursion.Id;
    }

    public async Task<List<PersonaResumenDto>> ListarClientesAsync()
    {
        var lista = await _clientes.ListarAsync();
        return lista.Select(c => new PersonaResumenDto(
            c.Id, c.NombreCompleto, c.Documento, c.Telefono, c.Email,
            c.Nacionalidad, $"{c.Reservas.Count} reservas", c.ObtenerResumenRol()
        )).ToList();
    }

    public async Task<int> CrearClienteAsync(CrearClienteDto dto)
    {
        var cliente = new Cliente(dto.NombreCompleto, dto.Documento, dto.Telefono, dto.Email, dto.Nacionalidad);
        await _clientes.AgregarAsync(cliente);
        await _clientes.GuardarCambiosAsync();
        return cliente.Id;
    }

    public async Task<List<PersonaResumenDto>> ListarGuiasAsync()
    {
        var lista = await _guias.ListarAsync();
        return lista.Select(g => new PersonaResumenDto(
            g.Id, g.NombreCompleto, g.Documento, g.Telefono, g.Email,
            g.Especialidad, $"{g.Certificacion} • {g.Idiomas}", g.ObtenerResumenRol()
        )).ToList();
    }

    public async Task<int> CrearGuiaAsync(CrearGuiaDto dto)
    {
        var guia = new Guia(dto.NombreCompleto, dto.Documento, dto.Telefono, dto.Email, dto.Certificacion, dto.Especialidad, dto.Idiomas);
        await _guias.AgregarAsync(guia);
        await _guias.GuardarCambiosAsync();
        return guia.Id;
    }

    public async Task<List<ReservaResumenDto>> ListarReservasAsync()
    {
        var lista = await _reservas.ListarCompletaAsync();
        return lista.Select(r => r.ToDto()).ToList();
    }

    public async Task<int> CrearReservaAsync(CrearReservaDto dto)
    {
        var excursion = await _excursiones.ObtenerPorIdAsync(dto.ExcursionId)
            ?? throw new ReglaNegocioException("La excursión no existe.");
        _ = await _clientes.ObtenerPorIdAsync(dto.ClienteId)
            ?? throw new ReglaNegocioException("El cliente no existe.");

        var participantes = dto.Participantes
            .Select(p => new Participante(p.NombreCompleto, p.Edad, p.NivelNado, p.ObservacionMedica ?? "Ninguna"))
            .ToList();

        excursion.ReservarCupos(participantes.Count);

        var reserva = new Reserva(excursion.Id, dto.ClienteId, excursion.PrecioPorPersona, participantes, dto.NotasOperativas ?? "");

        await _reservas.AgregarAsync(reserva);
        await _reservas.GuardarCambiosAsync();
        return reserva.Id;
    }

    public async Task RegistrarPagoAsync(RegistrarPagoDto dto)
    {
        var reserva = await _reservas.ObtenerPorIdCompletaAsync(dto.ReservaId)
            ?? throw new ReglaNegocioException("La reserva no existe.");

        reserva.RegistrarPago(dto.Monto, dto.MetodoPago, dto.Referencia);
        await _reservas.GuardarCambiosAsync();
    }

    public async Task CancelarReservaAsync(int reservaId)
    {
        var reserva = await _reservas.ObtenerPorIdCompletaAsync(reservaId)
            ?? throw new ReglaNegocioException("La reserva no existe.");

        reserva.Cancelar();
        reserva.Excursion?.LiberarCupos(reserva.CantidadParticipantes);
        await _reservas.GuardarCambiosAsync();
    }
}
