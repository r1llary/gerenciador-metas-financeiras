namespace GerenciadorMetasFinanceiras.Core.Models.Responses
{
    public class UsuarioResponse
    {
        public long Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool Ativo { get; set; }

        public DateTime DataCriacao { get; set; }

        public DateTime? DataAlteracao { get; set; }
    }
}