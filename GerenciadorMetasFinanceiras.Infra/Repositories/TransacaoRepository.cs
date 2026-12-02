using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Interfaces;
using GerenciadorMetasFinanceiras.Infra.Data;

namespace GerenciadorMetasFinanceiras.Infra.Repositories
{
    public class TransacaoRepository : ITransacaoRepository
    {
        private readonly GerenciadorMetasFinanceirasContext contexto;

        public TransacaoRepository(GerenciadorMetasFinanceirasContext contexto)
        {
            this.contexto = contexto;
        }

        public List<Transacao> ListarTransacoesPorMeta(long metaFinanceiraId)
        {
            return contexto.Transacoes
                .Where(t => t.MetaFinanceiraId == metaFinanceiraId)
                .ToList();
        }

        public void CadastrarTransacao(Transacao transacao)
        {
            contexto.Transacoes.Add(transacao);
            contexto.SaveChanges();
        }
    }
}