namespace Excursiones.Application.DTOs;

public record CrearClienteDto(
    string NombreCompleto,
    string Documento,
    string Telefono,
    string Email,
    string Nacionalidad
);

public record CrearGuiaDto(
    string NombreCompleto,
    string Documento,
    string Telefono,
    string Email,
    string Certificacion,
    string Especialidad,
    string Idiomas
);

public record PersonaResumenDto(
    int Id,
    string NombreCompleto,
    string Documento,
    string Telefono,
    string Email,
    string DetalleExtra,
    string SubDetalle,
    string ResumenRol
);
