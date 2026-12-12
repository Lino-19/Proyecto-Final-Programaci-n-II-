using Excursiones.Domain.Abstractions;

namespace Excursiones.Domain.Entities;

public class Cliente : Persona
{
    public string Nacionalidad { get; set; } = "República Dominicana";
    public List<Reserva> Reservas { get; set; } = new();

    public Cliente() { }

    public Cliente(string nombreCompleto, string documento, string telefono, string email, string nacionalidad = "República Dominicana")
        : base(nombreCompleto, documento, telefono, email)
    {
        Nacionalidad = nacionalidad;
    }

    public override string ObtenerResumenRol() => $"Cliente: {NombreCompleto} ({Documento})";
}
