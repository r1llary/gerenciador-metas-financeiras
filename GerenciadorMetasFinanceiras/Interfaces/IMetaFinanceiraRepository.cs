using GerenciadorMetasFinanceiras.Core.Domain.Entities;

namespace GerenciadorMetasFinanceiras.Core.Interfaces
{
    public interface IMetaFinanceiraRepository
    {
        List<MetaFinanceira> ListarMetas();

        List<MetaFinanceira> ListarMetasPorUsuario(long usuarioId);

        MetaFinanceira? ConsultarMeta(long id);

        void CadastrarMeta(MetaFinanceira meta);

        void AtualizarMeta(MetaFinanceira meta);

        void ExcluirMeta(long id);
    }
}