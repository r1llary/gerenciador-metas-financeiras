
using GerenciadorMetasFinanceiras.Core.Enums;

namespace GerenciadorMetasFinanceiras.Core.Domain.Entities
{
    public class Transacao
    {
        public long Id { get; set; }
        public long MetaFinanceiraId { get; private set; }
        public TipoTransacao Tipo { get; private set; }
        public decimal Valor { get; private set; }
        public DateTime Data { get; private set; }

        public Transacao(long metaFinanceiraId, TipoTransacao tipo, decimal valor)
        {
            MetaFinanceiraId = metaFinanceiraId;
            Tipo = tipo;
            Valor = valor;
            Data = DateTime.UtcNow;
        }
    }
}
