namespace Excursiones.Domain.Abstractions;

public abstract class Persona : EntidadBase
{
    public string NombreCompleto { get; protected set; } = string.Empty;
    public string Documento { get; protected set; } = string.Empty;
    public string Telefono { get; protected set; } = string.Empty;
    public string Email { get; protected set; } = string.Empty;

    protected Persona() { }

    protected Persona(string nombreCompleto, string documento, string telefono, string email)
    {
        if (string.IsNullOrWhiteSpace(nombreCompleto))
            throw new ArgumentException("El nombre completo es obligatorio.", nameof(nombreCompleto));

        NombreCompleto = nombreCompleto.Trim();
        Documento = documento.Trim();
        Telefono = telefono.Trim();
        Email = email.Trim();
    }

    public abstract string ObtenerResumenRol();
}
