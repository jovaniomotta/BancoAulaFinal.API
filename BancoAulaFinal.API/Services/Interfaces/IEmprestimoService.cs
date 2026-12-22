using BancoAulaFinal.API.Dtos;
using BancoAulaFinal.API.Models.Enums;

namespace BancoAulaFinal.API.Services.Interfaces;

public interface IEmprestimoService
{
    Task<EmprestimoDetalheDto> SolicitarEmprestimoAsync(SolicitarEmprestimoDto dto);
    Task<IEnumerable<EmprestimoResumoDto>> ListarEmprestimosAsync(int? clienteId, StatusEmprestimo? status);
    Task<EmprestimoDetalheDto> BuscarEmprestimoPorIdAsync(int id);
    Task<ParcelaResponseDto> PagarParcelaAsync(int emprestimoId, int numeroParcela);
}
