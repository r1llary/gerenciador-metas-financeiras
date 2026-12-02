
namespace GerenciadorMetasFinanceiras.Core.Models.Requests
{
    public class AtualizarMetaFinanceiraRequest
    {
        public string Nome { get; set; } = string.Empty;
        public decimal ValorObjetivo { get; set; }
    }
}
