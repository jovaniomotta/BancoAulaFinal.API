using System.Collections.Generic;
using BancoAulaFinal.API.Models.Enums;

namespace BancoAulaFinal.API.Models.Entidades;

public class Conta
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int AgenciaId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public TipoConta Tipo { get; set; }
    public decimal Saldo { get; set; }
    public bool Ativa { get; set; } = true;

    public Cliente Cliente { get; set; } = null!;
    public Agencia Agencia { get; set; } = null!;
    //public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
    //public ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();
   //public ICollection<Cartao> Cartoes { get; set; } = new List<Cartao>();
}
