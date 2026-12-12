using Excursiones.Application.DTOs;
using Excursiones.Application.Services;
using Excursiones.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Excursiones.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExcursionesController : ControllerBase
{
    private readonly OperacionAcuaticaService _service;
    public ExcursionesController(OperacionAcuaticaService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.ListarExcursionesAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CrearExcursionDto dto)
    {
        try
        {
            var id = await _service.CrearExcursionAsync(dto);
            return Ok(new { id });
        }
        catch (ReglaNegocioException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
