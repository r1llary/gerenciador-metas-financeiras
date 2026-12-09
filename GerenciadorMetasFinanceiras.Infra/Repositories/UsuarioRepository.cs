using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Interfaces;
using GerenciadorMetasFinanceiras.Infra.Data;
using Microsoft.EntityFrameworkCore;
namespace GerenciadorMetasFinanceiras.Infra.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly GerenciadorMetasFinanceirasContext contexto;

        public UsuarioRepository(GerenciadorMetasFinanceirasContext contexto)
        {
            this.contexto = contexto;
        }

        public List<Usuario> ListarUsuarios()
        {
            return contexto.Usuarios.ToList();
        }

        public List<Usuario> PesquisarUsuarios(string termo)
        {
            return contexto.Usuarios
                .Where(u => EF.Functions.Like(u.Nome, $"%{termo}%") || EF.Functions.Like(u.Email, $"%{termo}%"))
                .ToList();
        }

        public Usuario? ConsultarUsuario(long id)
        {
            return contexto.Usuarios.Find(id);
        }

        public Usuario? ConsultarUsuarioPorEmail(string email)
        {
            return contexto.Usuarios.FirstOrDefault(u => u.Email == email);
        }

        public void CadastrarUsuario(Usuario usuario)
        {
            contexto.Usuarios.Add(usuario);
            contexto.SaveChanges();
        }

        public void AtualizarUsuario(Usuario usuario)
        {
            contexto.Usuarios.Update(usuario);
            contexto.SaveChanges();
        }

        public void ExcluirUsuario(long id)
        {
            Usuario? usuario = ConsultarUsuario(id);

            if (usuario != null)
            {
                contexto.Usuarios.Remove(usuario);
                contexto.SaveChanges();
            }
        }
    }
}