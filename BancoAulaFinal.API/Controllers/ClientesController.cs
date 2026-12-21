using BancoAulaFinal.API.Dtos;
using BancoAulaFinal.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancoAulaFinal.API.Controllers;

[ApiController]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _service;

    public ClientesController(IClienteService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ClienteResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarClientes()
    {
        var clientes = await _service.ListarClientesAsync();
        return Ok(clientes);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BuscarClientePorId(int id)
    {
        var cliente = await _service.BuscarClientePorIdAsync(id);
        return Ok(cliente);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CadastrarCliente([FromBody] CadastrarClienteDto dto)
    {
        var clienteCriado = await _service.CadastrarClienteAsync(dto);
        return CreatedAtAction(nameof(BuscarClientePorId), new { id = clienteCriado.Id }, clienteCriado);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AtualizarCliente(int id, [FromBody] AtualizarClienteDto dto)
    {
        await _service.AtualizarClienteAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RemoverCliente(int id)
    {
        await _service.RemoverClienteAsync(id);
        return NoContent();
    }
}
