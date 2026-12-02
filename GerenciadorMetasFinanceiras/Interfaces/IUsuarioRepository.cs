
using GerenciadorMetasFinanceiras.Core.Domain.Entities;

namespace GerenciadorMetasFinanceiras.Core.Interfaces
{
    public interface IUsuarioRepository
    {
        List<Usuario> ListarUsuarios();

        Usuario? ConsultarUsuario(long id);

        Usuario? ConsultarUsuarioPorEmail(string email);

        void CadastrarUsuario(Usuario usuario);

        void AtualizarUsuario(Usuario usuario);

        void ExcluirUsuario(long id);
    }
}
