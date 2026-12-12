using Excursiones.Domain.Abstractions;
using Excursiones.Domain.Enums;
using Excursiones.Domain.Exceptions;

namespace Excursiones.Domain.Entities;

public class Reserva : EntidadBase
{
    public string CodigoReserva { get; private set; } = string.Empty;
    public int ExcursionId { get; private set; }
    public Excursion? Excursion { get; set; }
    public int ClienteId { get; private set; }
    public Cliente? Cliente { get; set; }
    public DateTime FechaReserva { get; private set; }
    public decimal PrecioUnitarioCongelado { get; private set; }
    public string NotasOperativas { get; private set; } = string.Empty;
    public EstadoReserva Estado { get; private set; }

    public List<Participante> Participantes { get; private set; } = new();
    public List<Pago> Pagos { get; private set; } = new();

    public Reserva() { }

    public Reserva(int excursionId, int clienteId, decimal precioUnitario, IEnumerable<Participante> participantes, string notasOperativas = "")
    {
        var lista = participantes.ToList();
        if (lista.Count == 0)
            throw new ReglaNegocioException("La reserva debe incluir al menos un participante.");

        CodigoReserva = $"RES-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
        ExcursionId = excursionId;
        ClienteId = clienteId;
        FechaReserva = DateTime.UtcNow;
        PrecioUnitarioCongelado = precioUnitario;
        NotasOperativas = notasOperativas.Trim();
        Estado = EstadoReserva.PendientePago;
        Participantes = lista;
    }

    public int CantidadParticipantes => Participantes.Count;
    public decimal TotalPagar() => PrecioUnitarioCongelado * Participantes.Count;
    public decimal TotalPagado() => Pagos.Sum(p => p.Monto);
    public decimal SaldoPendiente() => Math.Max(0, TotalPagar() - TotalPagado());

    // Sobrecarga 1: pago simple
    public void RegistrarPago(decimal monto) => RegistrarPago(monto, "Efectivo", "S/N");

    // Sobrecarga 2: pago con método y comprobante
    public void RegistrarPago(decimal monto, string metodoPago, string referencia)
    {
        if (Estado == EstadoReserva.Cancelada)
            throw new ReglaNegocioException("No se pueden registrar pagos en una reserva cancelada.");
        if (monto > SaldoPendiente() + 0.01m)
            throw new ReglaNegocioException($"El monto ({monto:C}) supera el saldo pendiente ({SaldoPendiente():C}).");

        Pagos.Add(new Pago(monto, DateTime.UtcNow, metodoPago, referencia));

        if (SaldoPendiente() <= 0.01m)
            Estado = EstadoReserva.Confirmada;
    }

    public void Cancelar()
    {
        if (Estado == EstadoReserva.Cancelada)
            throw new ReglaNegocioException("La reserva ya se encuentra cancelada.");
        Estado = EstadoReserva.Cancelada;
    }
}
