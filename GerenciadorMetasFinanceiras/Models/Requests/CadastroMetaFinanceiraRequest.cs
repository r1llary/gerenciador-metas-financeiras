namespace GerenciadorMetasFinanceiras.Core.Models.Requests
{
    public class CadastroMetaFinanceiraRequest
    {
        public string Nome { get; set; } = string.Empty;
        public decimal ValorObjetivo { get; set; }
        public long UsuarioId { get; set; }
    }
}