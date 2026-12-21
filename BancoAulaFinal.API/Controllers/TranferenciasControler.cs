using BancoAulaFinal.API.Dtos;
using BancoAulaFinal.API.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BancoAulaFinal.API.Controllers;

[ApiController]
[Route("api/transferencias")]
public class TransferenciasController : ControllerBase
{
    private readonly IOperacaoBancariaService _service;

    public TransferenciasController(IOperacaoBancariaService service) => _service = service;

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transferir([FromBody] TransferenciaRequestDto dto)
    {
        await _service.TransferirAsync(dto);
        return NoContent();
    }
}
