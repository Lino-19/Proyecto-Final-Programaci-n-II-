using Excursiones.Application.DTOs;
using Excursiones.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Excursiones.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonasController : ControllerBase
{
    private readonly OperacionAcuaticaService _service;
    public PersonasController(OperacionAcuaticaService service) => _service = service;

    [HttpGet("clientes")]
    public async Task<IActionResult> GetClientes() => Ok(await _service.ListarClientesAsync());

    [HttpPost("clientes")]
    public async Task<IActionResult> PostCliente([FromBody] CrearClienteDto dto)
    {
        var id = await _service.CrearClienteAsync(dto);
        return Ok(new { id });
    }

    [HttpGet("guias")]
    public async Task<IActionResult> GetGuias() => Ok(await _service.ListarGuiasAsync());

    [HttpPost("guias")]
    public async Task<IActionResult> PostGuia([FromBody] CrearGuiaDto dto)
    {
        var id = await _service.CrearGuiaAsync(dto);
        return Ok(new { id });
    }
}
