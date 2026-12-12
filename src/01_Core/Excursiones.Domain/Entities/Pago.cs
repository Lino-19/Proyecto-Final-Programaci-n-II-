using Excursiones.Domain.Abstractions;
using Excursiones.Domain.Exceptions;

namespace Excursiones.Domain.Entities;

public class Pago : EntidadBase
{
    public int ReservaId { get; set; }
    public Reserva? Reserva { get; set; }
    public decimal Monto { get; private set; }
    public DateTime FechaPago { get; private set; }
    public string MetodoPago { get; private set; } = "Efectivo";
    public string Referencia { get; private set; } = string.Empty;

    public Pago() { }

    public Pago(decimal monto, DateTime fechaPago, string metodoPago = "Efectivo", string referencia = "")
    {
        if (monto <= 0)
            throw new ReglaNegocioException("El monto del pago debe ser mayor que cero.");

        Monto = monto;
        FechaPago = fechaPago;
        MetodoPago = metodoPago;
        Referencia = referencia;
    }
}
