using System.ComponentModel.DataAnnotations;
using BancoAulaFinal.API.Models.Enums;

namespace BancoAulaFinal.API.Dtos;

public record SolicitarEmprestimoDto(
    [Required] 
    int ClienteId,
    [Required] 
    int ContaId,
    [Required] 
    decimal ValorSolicitado,
    [Required] 
    int QuantidadeParcelas);

public record ParcelaResponseDto(
    int Id,
    int Numero,
    decimal Valor,
    DateTime DataVencimento,
    StatusParcela Status,
    DateTime? DataPagamento);

public record EmprestimoResumoDto(
    int Id,
    int ClienteId,
    int ContaId,
    decimal ValorSolicitado,
    decimal TaxaJurosMensal,
    int QuantidadeParcelas,
    StatusEmprestimo Status,
    string? MotivoRecusa,
    DateTime DataSolicitacao);

public record EmprestimoDetalheDto(
    int Id,
    int ClienteId,
    int ContaId,
    decimal ValorSolicitado,
    decimal TaxaJurosMensal,
    int QuantidadeParcelas,
    StatusEmprestimo Status,
    string? MotivoRecusa,
    DateTime DataSolicitacao,
    decimal ValorTotalAPagar,
    IEnumerable<ParcelaResponseDto> Parcelas);
