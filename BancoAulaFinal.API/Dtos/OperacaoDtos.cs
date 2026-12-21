using System.ComponentModel.DataAnnotations;
using BancoAulaFinal.API.Models.Enums;

namespace BancoAulaFinal.API.Dtos;

public record MovimentacaoContaDto(
    [Required(ErrorMessage = "O valor é obrigatório.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
    decimal Valor,
    string? Descricao);

public record TransferenciaRequestDto(
    [Required] int ContaOrigemId,
    [Required] int ContaDestinoId,
    [Required(ErrorMessage = "O valor é obrigatório.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
    decimal Valor,
    string? Descricao);

public record TransacaoResponseDto(
    int Id,
    int ContaId,
    string Descricao,
    TipoTransacao Tipo,
    decimal Valor,
    DateTime DataHora);

public record ExtratoResponseDto(
    int ContaId,
    string NumeroConta,
    decimal SaldoAtual,
    IEnumerable<TransacaoResponseDto> Transacoes);
