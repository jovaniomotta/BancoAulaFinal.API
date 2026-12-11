using System.Collections.Generic;

namespace BancoAulaFinal.API.Models.Entidades;

public class Agencia
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;

    public ICollection<Conta> Contas { get; set; } = new List<Conta>();
}
