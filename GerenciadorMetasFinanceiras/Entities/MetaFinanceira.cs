
namespace GerenciadorMetasFinanceiras.Core.Entities
{
    public class MetaFinanceira
    {
        public long Id { get; set; }
        public long UsuarioId { get; private set; }
        public string Nome { get; private set; }
        public decimal ValorObjetivo { get; private set; }

        public MetaFinanceira(string nome, decimal valorObjetivo, long usuarioId)
        {
            if (valorObjetivo <= 0)
            {
                throw new ArgumentException("O valor da meta deve ser maior que zero.");
            }

            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("A meta precisa ter um nome e não pode conter apenas espaços.");
            }

            if (usuarioId <= 0)
            {
                throw new ArgumentException("A meta deve estar vinculada a um usuário válido.");
            }

            UsuarioId = usuarioId;
            Nome = nome;
            ValorObjetivo = valorObjetivo;
        }

        public void AtualizarValorObjetivo(decimal novoValor)
        {
            if (novoValor <= 0)
            {
                throw new ArgumentException("O valor atualizado deve ser maior que zero.");
            }

            ValorObjetivo = novoValor;
        }

        public void AtualizarNome(string novoNome)
        {
            if (string.IsNullOrWhiteSpace(novoNome))
            {
                throw new ArgumentException("A meta precisa ter um nome e não pode conter apenas espaços.");
            }

            Nome = novoNome;
        }
    }
}
