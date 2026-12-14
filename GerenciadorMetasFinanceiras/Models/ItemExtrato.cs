using GerenciadorMetasFinanceiras.Core.Domain.Entities;

namespace GerenciadorMetasFinanceiras.Core.Models
{
    public class ItemExtrato
    {
        public Transacao Transacao { get; set; } = null!;
        public decimal SaldoApos { get; set; }
    }
}
