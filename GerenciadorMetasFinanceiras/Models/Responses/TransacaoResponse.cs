using GerenciadorMetasFinanceiras.Core.Enums;

namespace GerenciadorMetasFinanceiras.Core.Models.Responses
{
    public class TransacaoResponse
    {
        public long Id { get; set; }
        public long MetaFinanceiraId { get; set; }
        public TipoTransacao Tipo { get; set; }
        public decimal Valor { get; set; }
        public DateTime Data { get; set; }

        public decimal SaldoApos { get; set; }
    }
}