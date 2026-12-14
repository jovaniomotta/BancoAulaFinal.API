using BancoAulaFinal.API.Dtos;
using BancoAulaFinal.API.Models.Enums;

namespace BancoAulaFinal.API.Services.Interfaces;

public interface IContaService
{
    Task<IEnumerable<ContaResumoDto>> ListarContasAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa);
    Task<ContaDetalheDto> BuscarContaPorIdAsync(int id);
    Task<ContaResumoDto> AbrirContaAsync(AbrirContaDto dto);
    Task EncerrarContaAsync(int id);
}
