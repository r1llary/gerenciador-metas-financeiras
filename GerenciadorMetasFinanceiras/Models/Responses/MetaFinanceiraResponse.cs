namespace GerenciadorMetasFinanceiras.Core.Models.Responses
{
    public class MetaFinanceiraResponse
    {
        public long Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal ValorObjetivo { get; set; }
        public decimal ValorEconomizado { get; set; }
        public bool Concluida { get; set; }
        public int PercentualProgresso { get; set; }
        public long UsuarioId { get; set; }
        public string NomeUsuario { get; set; } = string.Empty;
    }
}