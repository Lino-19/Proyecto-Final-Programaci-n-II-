namespace Excursiones.Application.DTOs;

public record ParticipanteInputDto(
    string NombreCompleto,
    int Edad,
    string NivelNado,
    string? ObservacionMedica
);

public record CrearReservaDto(
    int ExcursionId,
    int ClienteId,
    string? NotasOperativas,
    List<ParticipanteInputDto> Participantes
);

public record RegistrarPagoDto(
    int ReservaId,
    decimal Monto,
    string MetodoPago,
    string Referencia
);

public record ReservaResumenDto(
    int Id,
    string CodigoReserva,
    string ExcursionTitulo,
    DateTime FechaSalida,
    string ClienteNombre,
    int ParticipantesCount,
    List<string> NombresParticipantes,
    decimal TotalPagar,
    decimal TotalPagado,
    decimal SaldoPendiente,
    string NotasOperativas,
    string Estado
);
