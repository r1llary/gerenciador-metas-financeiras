using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Interfaces;
using GerenciadorMetasFinanceiras.Core.Models;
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

        public ResultadoPaginado<Usuario> ListarUsuariosPaginado(string? busca, string ordenarPor, bool crescente, int pagina, int tamanhoPagina){
            IQueryable<Usuario> query = contexto.Usuarios;

            if (!string.IsNullOrWhiteSpace(busca))
            {
                query = query.Where(u => EF.Functions.Like(u.Nome, $"%{busca}%") || EF.Functions.Like(u.Email, $"%{busca}%"));
            }
                query = ordenarPor switch
                {
                    "email" => crescente ? query.OrderBy(u => u.Email.ToLower()) : query.OrderByDescending(u => u.Email.ToLower()),
                    "dataCriacao" => crescente ? query.OrderBy(u => u.DataCriacao) : query.OrderByDescending(u => u.DataCriacao),
                    _ => crescente ? query.OrderBy(u => u.Nome.ToLower()) : query.OrderByDescending(u => u.Nome.ToLower())
                };

                int totalRegistros = query.Count();

                List<Usuario> itens = query.Skip((pagina - 1) * tamanhoPagina).Take(tamanhoPagina).ToList();
                return new ResultadoPaginado<Usuario>
                {
                    Itens = itens,
                    TotalRegistros = totalRegistros,
                    Pagina = pagina,
                    TamanhoPagina = tamanhoPagina
                };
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