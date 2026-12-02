namespace GerenciadorMetasFinanceiras.Core.Models.Requests
{
    public class CadastrarMetaFinanceiraRequest
    {
        public string Nome { get; set; } = string.Empty;
        public decimal ValorObjetivo { get; set; }
        public long UsuarioId { get; set; }
    }
}