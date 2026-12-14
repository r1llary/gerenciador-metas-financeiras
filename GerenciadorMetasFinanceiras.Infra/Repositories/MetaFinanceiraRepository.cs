using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Interfaces;
using GerenciadorMetasFinanceiras.Core.Models;
using GerenciadorMetasFinanceiras.Infra.Data;

namespace GerenciadorMetasFinanceiras.Infra.Repositories
{
    public class MetaFinanceiraRepository : IMetaFinanceiraRepository
    {
        private readonly GerenciadorMetasFinanceirasContext contexto;

        public MetaFinanceiraRepository(GerenciadorMetasFinanceirasContext contexto)
        {
            this.contexto = contexto;
        }

        public List<MetaFinanceira> ListarMetas()
        {
            return contexto.MetasFinanceiras.ToList();
        }

        public List<MetaFinanceira> ListarMetasPorUsuario(long usuarioId)
        {
            return contexto.MetasFinanceiras.Where(m => m.UsuarioId == usuarioId).ToList();
        }
        public ResultadoPaginado<MetaFinanceira> ListarMetasPaginado(long? usuarioId, string ordenarPor, bool crescente, int pagina, int tamanhoPagina)
        {
            IQueryable<MetaFinanceira> consulta = contexto.MetasFinanceiras;

            if (usuarioId != null)
            {
                consulta = consulta.Where(m => m.UsuarioId == usuarioId);
            }

            consulta = ordenarPor switch
            {
                "valorobjetivo" => crescente ? consulta.OrderBy(m => (double)m.ValorObjetivo) : consulta.OrderByDescending(m => (double)m.ValorObjetivo),
                _ => crescente ? consulta.OrderBy(m => m.Nome.ToLower()) : consulta.OrderByDescending(m => m.Nome.ToLower())
            };

            int totalRegistros = consulta.Count();

            List<MetaFinanceira> itens = consulta
                .Skip((pagina - 1) * tamanhoPagina)
                .Take(tamanhoPagina)
                .ToList();

            return new ResultadoPaginado<MetaFinanceira>
            {
                Itens = itens,
                TotalRegistros = totalRegistros,
                Pagina = pagina,
                TamanhoPagina = tamanhoPagina
            };
        }

        public MetaFinanceira? ConsultarMeta(long id)
        {
            return contexto.MetasFinanceiras.Find(id);
        }

        public void CadastrarMeta(MetaFinanceira meta)
        {
            contexto.MetasFinanceiras.Add(meta);
            contexto.SaveChanges();
        }

        public void AtualizarMeta(MetaFinanceira meta)
        {
            contexto.MetasFinanceiras.Update(meta);
            contexto.SaveChanges();
        }

        public void ExcluirMeta(long id)
        {
            MetaFinanceira? meta = ConsultarMeta(id);

            if (meta != null)
            {
                contexto.MetasFinanceiras.Remove(meta);
                contexto.SaveChanges();
            }
        }
    }
}