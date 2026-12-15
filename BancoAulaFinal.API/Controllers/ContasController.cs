using BancoAulaFinal.API.Dtos;
using BancoAulaFinal.API.Models.Enums;
using BancoAulaFinal.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancoAulaFinal.API.Controllers;

[ApiController]
[Route("api/contas")]
public class ContasController : ControllerBase
{
    private readonly IContaService _service;

    public ContasController(IContaService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ContaResumoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarContas(
        [FromQuery] int? clienteId,
        [FromQuery] int? agenciaId,
        [FromQuery] TipoConta? tipo,
        [FromQuery] bool? ativa)
    {
        var contas = await _service.ListarContasAsync(clienteId, agenciaId, tipo, ativa);
        return Ok(contas);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ContaDetalheDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BuscarContaPorId(int id)
    {
        var conta = await _service.BuscarContaPorIdAsync(id);
        return Ok(conta);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ContaResumoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AbrirConta([FromBody] AbrirContaDto dto)
    {
        var contaCriada = await _service.AbrirContaAsync(dto);
        return CreatedAtAction(nameof(BuscarContaPorId), new { id = contaCriada.Id }, contaCriada);
    }

    [HttpPatch("{id:int}/encerrar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> EncerrarConta(int id)
    {
        await _service.EncerrarContaAsync(id);
        return NoContent();
    }
}
