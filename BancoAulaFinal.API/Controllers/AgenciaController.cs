using BancoAulaFinal.API.Dtos;
using BancoAulaFinal.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancoAulaFinal.API.Controllers;

[ApiController]
[Route("api/agencias")]
public class AgenciasController : ControllerBase
{
    private readonly IAgenciaService _service;

    public AgenciasController(IAgenciaService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AgenciaResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarAgencias()
    {
        var agencias = await _service.ListarAgenciasAsync();
        return Ok(agencias);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AgenciaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BuscarAgenciaPorId(int id)
    {
        var agencia = await _service.BuscarAgenciaPorIdAsync(id);
        return Ok(agencia);
    }

    [HttpPost]
    [ProducesResponseType(typeof(AgenciaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CadastrarAgencia([FromBody] CadastrarAgenciaDto dto)
    {
        var agenciaCriada = await _service.CadastrarAgenciaAsync(dto);
        return CreatedAtAction(nameof(BuscarAgenciaPorId), new { id = agenciaCriada.Id }, agenciaCriada);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AtualizarAgencia(int id, [FromBody] AtualizarAgenciaDto dto)
    {
        await _service.AtualizarAgenciaAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RemoverAgencia(int id)
    {
        await _service.RemoverAgenciaAsync(id);
        return NoContent();
    }
}
