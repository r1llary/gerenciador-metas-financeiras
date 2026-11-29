
using GerenciadorMetasFinanceiras.Core.Entities;

namespace GerenciadorMetasFinanceiras.Core.Interfaces
{
    public interface ITransacaoRepository
    {
        List<Transacao> ListarTransacoesPorMeta(long metaFinanceiraId);

        void CadastrarTransacao(Transacao transacao);
    }
}
