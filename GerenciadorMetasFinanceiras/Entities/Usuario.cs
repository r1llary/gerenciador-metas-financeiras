
namespace GerenciadorMetasFinanceiras.Core.Entities
{
    public class Usuario
    {
        public long Id { get; set; }
        public string Nome { get; private set; }
        public string Email { get; private set; }

        public Usuario(string nome, string email)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("O nome do usuário é obrigatório.");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("O e-mail do usuário é obrigatório.");
            }

            Nome = nome;
            Email = email;
        }

        public void AtualizarNome(string novoNome)
        {
            if (string.IsNullOrWhiteSpace(novoNome))
            {
                throw new ArgumentException("O nome do usuário é obrigatório.");
            }

            Nome = novoNome;
        }

        public void AtualizarEmail(string novoEmail)
        {
            if (string.IsNullOrWhiteSpace(novoEmail))
            {
                throw new ArgumentException("O e-mail do usuário é obrigatório.");
            }

            Email = novoEmail;
        }
    }
}
