using Excursiones.Domain.Abstractions;
using Excursiones.Domain.Enums;
using Excursiones.Domain.Exceptions;

namespace Excursiones.Domain.Entities;

public class Excursion : EntidadBase
{
    public string Titulo { get; private set; } = string.Empty;
    public string Ubicacion { get; private set; } = string.Empty;
    public string PuntoEncuentro { get; private set; } = string.Empty;
    public CategoriaExcursion Categoria { get; private set; } = CategoriaExcursion.Catamaran;
    public DateTime FechaSalida { get; private set; }
    public int DuracionHoras { get; private set; }
    public decimal PrecioPorPersona { get; private set; }
    public int CupoMaximo { get; private set; }
    public int CupoDisponible { get; private set; }
    public int GuiaId { get; private set; }
    public Guia? Guia { get; set; }
    public List<Reserva> Reservas { get; set; } = new();

    public Excursion() { }

    public Excursion(string titulo, string ubicacion, string puntoEncuentro, CategoriaExcursion categoria, DateTime fechaSalida, int duracionHoras, decimal precioPorPersona, int cupoMaximo, int guiaId)
    {
        if (cupoMaximo <= 0)
            throw new ReglaNegocioException("El cupo máximo debe ser mayor que cero.");
        if (precioPorPersona < 0)
            throw new ReglaNegocioException("El precio por persona no puede ser negativo.");

        Titulo = titulo.Trim();
        Ubicacion = ubicacion.Trim();
        PuntoEncuentro = string.IsNullOrWhiteSpace(puntoEncuentro) ? "Muelle Principal" : puntoEncuentro.Trim();
        Categoria = categoria;
        FechaSalida = fechaSalida;
        DuracionHoras = duracionHoras;
        PrecioPorPersona = precioPorPersona;
        CupoMaximo = cupoMaximo;
        CupoDisponible = cupoMaximo;
        GuiaId = guiaId;
    }

    // Sobrecarga 1: reservar cantidad específica de cupos
    public void ReservarCupos(int cantidad)
    {
        if (cantidad <= 0)
            throw new ReglaNegocioException("La cantidad de cupos a reservar debe ser mayor que cero.");
        if (cantidad > CupoDisponible)
            throw new ReglaNegocioException($"Solo quedan {CupoDisponible} cupos disponibles para '{Titulo}'.");

        CupoDisponible -= cantidad;
    }

    // Sobrecarga 2: reserva de embarcación/grupo privado
    public void ReservarCupos(int cantidad, bool esGrupoPrivado)
    {
        if (esGrupoPrivado)
        {
            if (CupoDisponible < CupoMaximo)
                throw new ReglaNegocioException("Para grupo privado la excursión debe tener todos los cupos libres.");
            CupoDisponible = 0;
            return;
        }

        ReservarCupos(cantidad);
    }

    public void LiberarCupos(int cantidad)
    {
        if (cantidad <= 0) return;
        CupoDisponible = Math.Min(CupoMaximo, CupoDisponible + cantidad);
    }
}
