using Excursiones.Application.DTOs;
using Excursiones.Domain.Entities;

namespace Excursiones.Application.Mappers;

public static class OperacionMapper
{
    public static ExcursionResumenDto ToDto(this Excursion e) => new(
        e.Id,
        e.Titulo,
        e.Ubicacion,
        e.PuntoEncuentro,
        e.Categoria.ToString(),
        e.FechaSalida,
        e.DuracionHoras,
        e.PrecioPorPersona,
        e.CupoMaximo,
        e.CupoDisponible,
        e.Guia?.NombreCompleto ?? "Sin asignar"
    );

    public static ReservaResumenDto ToDto(this Reserva r) => new(
        r.Id,
        r.CodigoReserva,
        r.Excursion?.Titulo ?? "Excursión",
        r.Excursion?.FechaSalida ?? DateTime.MinValue,
        r.Cliente?.NombreCompleto ?? "Cliente",
        r.CantidadParticipantes,
        r.Participantes.Select(p => $"{p.NombreCompleto} ({p.Edad}a • {p.NivelNado})").ToList(),
        r.TotalPagar(),
        r.TotalPagado(),
        r.SaldoPendiente(),
        r.NotasOperativas,
        r.Estado.ToString()
    );
}
