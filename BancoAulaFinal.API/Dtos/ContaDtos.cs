using System.ComponentModel.DataAnnotations;
using BancoAulaFinal.API.Models.Enums;

namespace BancoAulaFinal.API.Dtos;

public record AbrirContaDto(
    [Required(ErrorMessage = "O ID do cliente é obrigatório.")]
    int ClienteId,

    [Required(ErrorMessage = "O ID da agência é obrigatório.")]
    int AgenciaId,

    [Required(ErrorMessage = "O número da conta é obrigatório.")]
    [StringLength(20, MinimumLength = 4)]
    string Numero,

    [Required(ErrorMessage = "O tipo da conta é obrigatório.")]
    TipoConta Tipo
);

public record ContaResumoDto(
    int Id,
    string Numero,
    TipoConta Tipo,
    decimal Saldo,
    bool Ativa,
    int ClienteId,
    int AgenciaId
);

public record ContaDetalheDto(
    int Id,
    string Numero,
    TipoConta Tipo,
    decimal Saldo,
    bool Ativa,
    ClienteRespostaDto Cliente,
    AgenciaRespostaDto Agencia
);
