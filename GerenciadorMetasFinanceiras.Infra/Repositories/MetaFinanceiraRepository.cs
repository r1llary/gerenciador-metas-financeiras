using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Interfaces;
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