namespace Excursiones.Domain.Abstractions;

public abstract class EntidadBase
{
    public int Id { get; set; }
    public DateTime FechaCreacion { get; protected set; } = DateTime.UtcNow;
    public bool Activo { get; set; } = true;
}
