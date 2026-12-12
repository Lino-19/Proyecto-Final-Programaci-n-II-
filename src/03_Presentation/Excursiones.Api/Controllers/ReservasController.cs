using Excursiones.Application.DTOs;
using Excursiones.Application.Services;
using Excursiones.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Excursiones.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservasController : ControllerBase
{
    private readonly OperacionAcuaticaService _service;
    public ReservasController(OperacionAcuaticaService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.ListarReservasAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CrearReservaDto dto)
    {
        try
        {
            var id = await _service.CrearReservaAsync(dto);
            return Ok(new { id, mensaje = "Reserva confirmada y cupos descontados." });
        }
        catch (ReglaNegocioException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("pagos")]
    public async Task<IActionResult> RegistrarPago([FromBody] RegistrarPagoDto dto)
    {
        try
        {
            await _service.RegistrarPagoAsync(dto);
            return Ok(new { mensaje = "Pago registrado correctamente." });
        }
        catch (ReglaNegocioException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id:int}/cancelar")]
    public async Task<IActionResult> Cancelar(int id)
    {
        try
        {
            await _service.CancelarReservaAsync(id);
            return Ok(new { mensaje = "Reserva cancelada y cupos liberados." });
        }
        catch (ReglaNegocioException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
