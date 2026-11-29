using GerenciadorMetasFinanceiras.Core.Entities;
using GerenciadorMetasFinanceiras.Core.Interfaces;

namespace GerenciadorMetasFinanceiras.Core.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository usuarioRepository;
        private readonly IMetaFinanceiraRepository metaFinanceiraRepository;

        public UsuarioService(
            IUsuarioRepository usuarioRepository,
            IMetaFinanceiraRepository metaFinanceiraRepository)
        {
            this.usuarioRepository = usuarioRepository;
            this.metaFinanceiraRepository = metaFinanceiraRepository;
        }

        public List<Usuario> ListarUsuarios()
        {
            return usuarioRepository.ListarUsuarios();
        }

        public Usuario? ConsultarUsuario(long id)
        {
            return usuarioRepository.ConsultarUsuario(id);
        }

        public Usuario CadastrarUsuario(string nome, string email)
        {
            Usuario? usuarioExistente =
                usuarioRepository.ConsultarUsuarioPorEmail(email);

            if (usuarioExistente != null)
            {
                throw new ArgumentException(
                    "Já existe um usuário cadastrado com este e-mail.");
            }

            Usuario usuario = new Usuario(nome, email);

            usuarioRepository.CadastrarUsuario(usuario);

            return usuario;
        }

        public Usuario? AtualizarUsuario(long id, string nome, string email)
        {
            Usuario? usuario = usuarioRepository.ConsultarUsuario(id);

            if (usuario == null)
            {
                return null;
            }

            Usuario? usuarioComEmail =
                usuarioRepository.ConsultarUsuarioPorEmail(email);

            if (usuarioComEmail != null && usuarioComEmail.Id != id)
            {
                throw new ArgumentException(
                    "Já existe outro usuário cadastrado com este e-mail.");
            }

            usuario.AtualizarNome(nome);
            usuario.AtualizarEmail(email);

            usuarioRepository.AtualizarUsuario(usuario);

            return usuario;
        }

        public bool ExcluirUsuario(long id)
        {
            Usuario? usuario = usuarioRepository.ConsultarUsuario(id);

            if (usuario == null)
            {
                return false;
            }

            foreach (MetaFinanceira meta in metaFinanceiraRepository.ListarMetas())
            {
                if (meta.UsuarioId == id)
                {
                    throw new InvalidOperationException(
                        "Não é possível excluir um usuário que possui metas financeiras.");
                }
            }

            usuarioRepository.ExcluirUsuario(id);

            return true;
        }
    }
}