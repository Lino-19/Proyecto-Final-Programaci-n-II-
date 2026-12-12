namespace Excursiones.Web.Models;

public record ExcursionViewModel(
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

public record PersonaViewModel(
    int Id,
    string NombreCompleto,
    string Documento,
    string Telefono,
    string Email,
    string DetalleExtra,
    string SubDetalle,
    string ResumenRol
);

public record ReservaViewModel(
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

public record ParticipanteDraft(string NombreCompleto, int Edad, string NivelNado, string ObservacionMedica);

public class ReservaFormModel
{
    public int ExcursionId { get; set; }
    public int ClienteId { get; set; }
    public string NotasOperativas { get; set; } = string.Empty;
}

public class PagoFormModel
{
    public int ReservaId { get; set; }
    public decimal Monto { get; set; }
    public string MetodoPago { get; set; } = "Transferencia Bancaria";
    public string Referencia { get; set; } = "TRX-2026";
}

public class ExcursionFormModel
{
    public string Titulo { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
    public string PuntoEncuentro { get; set; } = string.Empty;
    public int Categoria { get; set; } = 1;
    public DateTime FechaSalida { get; set; } = DateTime.Now.AddDays(5);
    public int DuracionHoras { get; set; } = 5;
    public decimal PrecioPorPersona { get; set; } = 70m;
    public int CupoMaximo { get; set; } = 20;
    public int GuiaId { get; set; }
}

public class ClienteFormModel
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Nacionalidad { get; set; } = "República Dominicana";
}

public class GuiaFormModel
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Certificacion { get; set; } = string.Empty;
    public string Especialidad { get; set; } = string.Empty;
    public string Idiomas { get; set; } = "Español / Inglés";
}
