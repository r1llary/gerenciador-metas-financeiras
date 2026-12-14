
using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Models;

namespace GerenciadorMetasFinanceiras.Core.Interfaces
{
    public interface IUsuarioRepository
    {
        List<Usuario> ListarUsuarios();

        List<Usuario> PesquisarUsuarios(string termo);

        ResultadoPaginado<Usuario> ListarUsuariosPaginado(string? busca, string ordenarPor, bool crescente, int pagina, int tamanhoPagina);
        Usuario? ConsultarUsuario(long id);

        Usuario? ConsultarUsuarioPorEmail(string email);

        void CadastrarUsuario(Usuario usuario);

        void AtualizarUsuario(Usuario usuario);

        void ExcluirUsuario(long id);
    }
}
