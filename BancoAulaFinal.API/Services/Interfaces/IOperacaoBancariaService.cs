using BancoAulaFinal.API.Dtos;
using BancoAulaFinal.API.Models.Enums;

namespace BancoAulaFinal.API.Services.Interfaces;

public interface IOperacaoBancariaService
{
    Task<TransacaoResponseDto> DepositarAsync(int contaId, MovimentacaoContaDto dto);
    Task<TransacaoResponseDto> SacarAsync(int contaId, MovimentacaoContaDto dto);
    Task TransferirAsync(TransferenciaRequestDto dto);
    Task<ExtratoResponseDto> ConsultarExtratoAsync(int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo);
}
