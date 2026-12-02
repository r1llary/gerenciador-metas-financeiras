
namespace GerenciadorMetasFinanceiras.Core.Domain.Entities
{
    public class MetaFinanceira
    {
        public long Id { get; set; }
        public long UsuarioId { get; private set; }
        public string Nome { get; private set; }
        public decimal ValorObjetivo { get; private set; }

        public MetaFinanceira(string nome, decimal valorObjetivo, long usuarioId)
        {
            UsuarioId = usuarioId;
            Nome = nome;
            ValorObjetivo = valorObjetivo;
        }

        public void AtualizarDados(string nome, decimal valorObjetivo)
        {
            Nome = nome;
            ValorObjetivo = valorObjetivo;
        }
    }
}
