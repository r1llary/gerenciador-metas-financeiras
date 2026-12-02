
namespace GerenciadorMetasFinanceiras.Core.Domain.Entities
{
    public class Usuario
    {
        public long Id { get; set; }
        public string Nome { get; private set; }
        public string Email { get; private set; }
        public bool Ativo { get; private set; }
        public DateTime DataCriacao { get; private set; }
        public DateTime? DataAlteracao { get; private set; }

        public Usuario(string nome, string email)
        {
            Nome = nome;
            Email = email;
            Ativo = true;
            DataCriacao = DateTime.UtcNow;
        }

        public void AtualizarNome(string novoNome)
        {
            Nome = novoNome;
            DataAlteracao = DateTime.UtcNow;
        }

        public void AtualizarEmail(string novoEmail)
        {
            Email = novoEmail;
            DataAlteracao = DateTime.UtcNow;
        }
    }
}
