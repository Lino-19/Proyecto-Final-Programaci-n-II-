using Excursiones.Domain.Abstractions;

namespace Excursiones.Domain.Entities;

public class Participante : EntidadBase
{
    public int ReservaId { get; set; }
    public Reserva? Reserva { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public int Edad { get; set; }
    public string NivelNado { get; set; } = "Intermedio";
    public string ObservacionMedica { get; set; } = "Ninguna";

    public Participante() { }

    public Participante(string nombreCompleto, int edad, string nivelNado = "Intermedio", string observacionMedica = "Ninguna")
    {
        NombreCompleto = nombreCompleto.Trim();
        Edad = edad;
        NivelNado = string.IsNullOrWhiteSpace(nivelNado) ? "Intermedio" : nivelNado.Trim();
        ObservacionMedica = string.IsNullOrWhiteSpace(observacionMedica) ? "Ninguna" : observacionMedica.Trim();
    }
}
