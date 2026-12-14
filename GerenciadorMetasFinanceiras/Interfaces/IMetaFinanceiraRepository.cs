using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Models;

namespace GerenciadorMetasFinanceiras.Core.Interfaces
{
    public interface IMetaFinanceiraRepository
    {
        List<MetaFinanceira> ListarMetas();

        List<MetaFinanceira> ListarMetasPorUsuario(long usuarioId);
        ResultadoPaginado<MetaFinanceira> ListarMetasPaginado(long? usuarioId, string ordenarPor, bool crescente, int pagina, int tamanhoPagina);
        MetaFinanceira? ConsultarMeta(long id);

        void CadastrarMeta(MetaFinanceira meta);

        void AtualizarMeta(MetaFinanceira meta);

        void ExcluirMeta(long id);
    }
}