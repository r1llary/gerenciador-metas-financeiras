
using GerenciadorMetasFinanceiras.Core.Enums;

namespace GerenciadorMetasFinanceiras.Core.Entities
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
            if (metaFinanceiraId <= 0)
            {
                throw new ArgumentException("A transação deve estar vinculada a uma meta financeira.");
            }

            if (!Enum.IsDefined(typeof(TipoTransacao), tipo))
            {
                throw new ArgumentException("O tipo de transação informado é inválido.");
            }

            if (valor <= 0)
            {
                throw new ArgumentException("O valor da transação deve ser maior que zero.");
            }

            MetaFinanceiraId = metaFinanceiraId;
            Tipo = tipo;
            Valor = valor;
            Data = DateTime.UtcNow;
        }
    }
}
