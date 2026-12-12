using Excursiones.Domain.Abstractions;

namespace Excursiones.Domain.Entities;

public class Guia : Persona
{
    public string Certificacion { get; set; } = "Primeros Auxilios Acuáticos";
    public string Especialidad { get; set; } = "Snorkel y Lancha";
    public string Idiomas { get; set; } = "Español / Inglés";
    public bool Disponible { get; set; } = true;
    public List<Excursion> Excursiones { get; set; } = new();

    public Guia() { }

    public Guia(string nombreCompleto, string documento, string telefono, string email, string certificacion, string especialidad, string idiomas = "Español / Inglés")
        : base(nombreCompleto, documento, telefono, email)
    {
        Certificacion = certificacion;
        Especialidad = especialidad;
        Idiomas = idiomas;
    }

    public override string ObtenerResumenRol() => $"Guía: {NombreCompleto} - {Especialidad} ({Idiomas})";
}
