using Excursiones.Domain.Enums;

namespace Excursiones.Application.DTOs;

public record CrearExcursionDto(
    string Titulo,
    string Ubicacion,
    string PuntoEncuentro,
    CategoriaExcursion Categoria,
    DateTime FechaSalida,
    int DuracionHoras,
    decimal PrecioPorPersona,
    int CupoMaximo,
    int GuiaId
);

public record ExcursionResumenDto(
    int Id,
    string Titulo,
    string Ubicacion,
    string PuntoEncuentro,
    string Categoria,
    DateTime FechaSalida,
    int DuracionHoras,
    decimal PrecioPorPersona,
    int CupoMaximo,
    int CupoDisponible,
    string NombreGuia
);
