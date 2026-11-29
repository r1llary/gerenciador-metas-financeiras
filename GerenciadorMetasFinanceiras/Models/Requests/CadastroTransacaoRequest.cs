using GerenciadorMetasFinanceiras.Core.Enums;

namespace GerenciadorMetasFinanceiras.Core.Models.Requests
{
    public class CadastroTransacaoRequest
    {
        public TipoTransacao Tipo { get; set; }
        public decimal Valor { get; set; }
    }
}