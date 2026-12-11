using System.ComponentModel.DataAnnotations;

namespace BancoAulaFinal.API.Dtos;

public record CadastrarAgenciaDto(
    [Required(ErrorMessage = "O nome da agência é obrigatório.")]
    [StringLength(100, MinimumLength = 3)]
    string Nome,

    [Required(ErrorMessage = "A cidade da agência é obrigatória.")]
    string Cidade
);

public record AtualizarAgenciaDto(
    [Required(ErrorMessage = "O nome da agência é obrigatório.")]
    [StringLength(100, MinimumLength = 3)]
    string Nome,

    [Required(ErrorMessage = "A cidade da agência é obrigatória.")]
    string Cidade
);

public record AgenciaRespostaDto(int Id, string Nome, string Cidade);
