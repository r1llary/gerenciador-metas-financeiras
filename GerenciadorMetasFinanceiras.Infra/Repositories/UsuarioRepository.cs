
using GerenciadorMetasFinanceiras.Core.Entities;
using GerenciadorMetasFinanceiras.Core.Interfaces;

namespace GerenciadorMetasFinanceiras.Infra.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly List<Usuario> usuarios = new List<Usuario>();
        private long proximoId = 1;

        public List<Usuario> ListarUsuarios()
        {
            return usuarios;
        }

        public Usuario? ConsultarUsuario(long id)
        {
            return usuarios.Find(u => u.Id == id);
        }

        public Usuario? ConsultarUsuarioPorEmail(string email)
        {
            return usuarios.Find(u => u.Email == email);
        }

        public void CadastrarUsuario(Usuario usuario)
        {
            usuario.Id = proximoId;
            proximoId++;

            usuarios.Add(usuario);
        }

        public void AtualizarUsuario(Usuario usuario)
        {
            int indice = usuarios.FindIndex(u => u.Id == usuario.Id);

            if (indice != -1)
            {
                usuarios[indice] = usuario;
            }
        }

        public void ExcluirUsuario(long id)
        {
            Usuario? usuario = ConsultarUsuario(id);

            if (usuario != null)
            {
                usuarios.Remove(usuario);
            }
        }
    }
}
